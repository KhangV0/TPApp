using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Interfaces;

namespace TPApp.Services.OpenApi
{
    public class ApiClientService : IApiClientService
    {
        private static readonly TimeSpan StatusCacheDuration = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan LastUsedUpdateInterval = TimeSpan.FromMinutes(5);
        private const string HashPrefix = "sha256:";

        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ApiClientService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // ── Secret helpers ────────────────────────────────────────────────
        // Mật khẩu là 32 byte ngẫu nhiên (entropy cao) nên SHA-256 là đủ và đủ nhanh
        // để kiểm tra trên mỗi request; không cần PBKDF2.

        public static string GenerateClientId() =>
            "tp_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(10)).ToLowerInvariant();

        /// <summary>Base64url (A-Z a-z 0-9 - _), không chứa ':' nên dùng được trong HTTP Basic.</summary>
        public static string GenerateSecret() =>
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');

        public static string HashSecret(string secret) =>
            HashPrefix + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

        public static bool VerifySecret(string secret, string storedHash)
        {
            if (string.IsNullOrEmpty(secret) || !storedHash.StartsWith(HashPrefix, StringComparison.Ordinal))
                return false;
            var expected = Encoding.ASCII.GetBytes(storedHash);
            var actual = Encoding.ASCII.GetBytes(HashSecret(secret));
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }

        // ── CRUD ──────────────────────────────────────────────────────────

        public async Task<(ApiClient Client, string Secret)> CreateAsync(ApiClient client, string? createdBy)
        {
            var secret = GenerateSecret();
            client.ClientId = GenerateClientId();
            client.SecretHash = HashSecret(secret);
            client.Created = DateTime.Now;
            client.CreatedBy = createdBy;

            _context.ApiClients.Add(client);
            await _context.SaveChangesAsync();
            return (client, secret);
        }

        public async Task<string?> RotateSecretAsync(int id, string? modifier)
        {
            var client = await _context.ApiClients.FirstOrDefaultAsync(x => x.Id == id);
            if (client == null) return null;

            var secret = GenerateSecret();
            client.SecretHash = HashSecret(secret);
            client.Modified = DateTime.Now;
            client.Modifier = modifier;
            await _context.SaveChangesAsync();
            InvalidateCache(client.ClientId);
            return secret;
        }

        // ── Authenticate ──────────────────────────────────────────────────

        public async Task<(ApiClientStatus? Client, ApiCredentialError Error)> AuthenticateAsync(
            string clientId, string clientSecret, string? ip)
        {
            var status = await GetStatusAsync(clientId);
            if (status == null || !VerifySecret(clientSecret, status.SecretHash))
                return (null, ApiCredentialError.InvalidClient);

            if (!status.IsActive) return (null, ApiCredentialError.Inactive);
            if (!status.IsUsable(DateTime.Now)) return (null, ApiCredentialError.Expired);
            if (!status.IsIpAllowed(ip)) return (null, ApiCredentialError.IpNotAllowed);

            await TouchLastUsedAsync(status.Id);
            return (status, ApiCredentialError.None);
        }

        /// <summary>Cập nhật LastUsedAt tối đa 1 lần / 5 phút để không ghi DB mỗi request.</summary>
        private async Task TouchLastUsedAsync(int id)
        {
            var key = "OpenApi:lastused:" + id;
            if (_cache.TryGetValue(key, out _)) return;
            _cache.Set(key, true, LastUsedUpdateInterval);

            await _context.ApiClients.Where(x => x.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastUsedAt, DateTime.Now));
        }

        // ── Status cache ──────────────────────────────────────────────────

        private async Task<ApiClientStatus?> GetStatusAsync(string clientId)
        {
            if (_cache.TryGetValue(CacheKey(clientId), out ApiClientStatus? cached))
                return cached;

            var client = await _context.ApiClients.AsNoTracking().FirstOrDefaultAsync(x => x.ClientId == clientId);
            var status = client == null ? null : ToStatus(client);
            _cache.Set(CacheKey(clientId), status, StatusCacheDuration);
            return status;
        }

        public void InvalidateCache(string clientId) => _cache.Remove(CacheKey(clientId));

        private static string CacheKey(string clientId) => "OpenApi:client:" + clientId;

        public static ApiClientStatus ToStatus(ApiClient c) => new(
            c.Id,
            c.ClientId,
            c.SecretHash,
            c.IsActive,
            c.ExpiresAt,
            OpenApiConstants.SplitList(c.Scopes).ToList(),
            OpenApiConstants.SplitList(c.AllowedIps).ToList(),
            c.RateLimitPerMinute > 0 ? c.RateLimitPerMinute : 60);
    }
}
