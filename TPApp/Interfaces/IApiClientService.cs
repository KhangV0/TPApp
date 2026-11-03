using TPApp.Entities;

namespace TPApp.Interfaces
{
    /// <summary>Snapshot (cached) của 1 client, dùng để xác thực mỗi request.</summary>
    public record ApiClientStatus(
        int Id,
        string ClientId,
        string SecretHash,
        bool IsActive,
        DateTime? ExpiresAt,
        IReadOnlyList<string> Scopes,
        IReadOnlyList<string> AllowedIps,
        int RateLimitPerMinute)
    {
        public bool IsUsable(DateTime now) => IsActive && (ExpiresAt == null || ExpiresAt > now);

        public bool IsIpAllowed(string? ip) =>
            AllowedIps.Count == 0 || (ip != null && AllowedIps.Contains(ip, StringComparer.OrdinalIgnoreCase));
    }

    public enum ApiCredentialError { None, InvalidClient, Inactive, Expired, IpNotAllowed }

    public interface IApiClientService
    {
        /// <summary>Tạo client mới. Trả về entity và mật khẩu gốc (chỉ hiển thị 1 lần).</summary>
        Task<(ApiClient Client, string Secret)> CreateAsync(ApiClient client, string? createdBy);

        /// <summary>Sinh mật khẩu mới, mật khẩu cũ hết hiệu lực ngay.</summary>
        Task<string?> RotateSecretAsync(int id, string? modifier);

        /// <summary>Xác thực client_id / client_secret của 1 request (dùng cache ~1 phút).</summary>
        Task<(ApiClientStatus? Client, ApiCredentialError Error)> AuthenticateAsync(string clientId, string clientSecret, string? ip);

        void InvalidateCache(string clientId);
    }
}
