using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TPApp.Controllers;
using TPApp.Data;
using TPApp.Models.OpenApi;

namespace TPApp.Services.OpenApi
{
    /// <summary>
    /// Tra cứu danh mục (cache) và dựng URL công khai cho Open Data API.
    /// </summary>
    public class OpenDataLookupService
    {
        private const int LangId = 1;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
        private static readonly Regex TagRegex = new("<[^>]+>", RegexOptions.Compiled);
        private static readonly Regex LineBreakRegex = new(@"<br\s*/?>|</(p|div|li|tr|h[1-6])>", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex SpaceRegex = new(@"[ \t\r ]+", RegexOptions.Compiled);

        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly string _mainDomain;

        public OpenDataLookupService(AppDbContext context, IMemoryCache cache, IConfiguration configuration)
        {
            _context = context;
            _cache = cache;
            _mainDomain = (configuration["AppSettings:MainDomain"] ?? "/").TrimEnd('/') + "/";
        }

        // ── Lookups (cached) ──────────────────────────────────────────────

        // Chỉ select Id/Title: một số entity lookup khai báo cột không có trong DB (vd. XuatXu.Domain).
        public Task<Dictionary<int, string?>> CategoriesAsync() =>
            CachedAsync("categories", () => _context.Categories.AsNoTracking()
                .Where(x => x.LanguageId == LangId)
                .Select(x => new { x.CatId, x.Title })
                .ToDictionaryAsync(x => x.CatId, x => x.Title));

        public Task<Dictionary<int, string?>> XuatXuAsync() =>
            CachedAsync("xuatxu", () => _context.XuatXus.AsNoTracking()
                .Select(x => new { x.Id, x.Title })
                .ToDictionaryAsync(x => x.Id, x => x.Title));

        public Task<Dictionary<int, string?>> MucDoAsync() =>
            CachedAsync("mucdo", () => _context.MucDos.AsNoTracking()
                .Select(x => new { x.Id, x.Title })
                .ToDictionaryAsync(x => x.Id, x => x.Title));

        private async Task<Dictionary<int, string?>> CachedAsync(string key, Func<Task<Dictionary<int, string?>>> factory) =>
            (await _cache.GetOrCreateAsync("OpenApi:lookup:" + key, e =>
            {
                e.AbsoluteExpirationRelativeToNow = CacheDuration;
                return factory();
            }))!;

        /// <summary>"12;15;20" → [{12, "..."}, ...] (bỏ id không tồn tại).</summary>
        public static IReadOnlyList<LookupItem> ResolveIds(string? idString, IReadOnlyDictionary<int, string?> lookup) =>
            OpenApiConstants.SplitList(idString)
                .Select(s => int.TryParse(s, out var n) ? n : -1)
                .Where(n => n > 0 && lookup.ContainsKey(n))
                .Distinct()
                .Select(n => new LookupItem(n, lookup[n]))
                .ToList();

        // ── URLs ──────────────────────────────────────────────────────────

        public string TechnologyUrl(int id, int productType, string? name) =>
            $"{_mainDomain}2-cong-nghe-thiet-bi/{productType}/{ProductController.MakeURLFriendly(name)}-{id}.html";

        public string OrganizationUrl(int id, string? name) =>
            $"{_mainDomain}nha-cung-ung/{ProductController.MakeURLFriendly(name)}-{id}.html";

        public string ExpertUrl(int id, string? name) =>
            $"{_mainDomain}chuyen-gia/{ProductController.MakeURLFriendly(name)}-{id}.html";

        /// <summary>Đường dẫn ảnh/file (tương đối hoặc tuyệt đối) → URL tuyệt đối gốc.</summary>
        public string? AbsoluteUrl(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            path = path.Trim();
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return path;
            return ProductController.CookedImageURL("org", path, _mainDomain);
        }

        // ── Text ──────────────────────────────────────────────────────────

        public static string? HtmlToText(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return null;
            var text = LineBreakRegex.Replace(html, "\n");
            text = WebUtility.HtmlDecode(TagRegex.Replace(text, " "));
            var lines = text.Split('\n')
                .Select(l => SpaceRegex.Replace(l, " ").Trim())
                .Where(l => l.Length > 0);
            return string.Join("\n", lines);
        }

        public static string ProductTypeName(int productType) => productType switch
        {
            1 => "Công nghệ",
            2 => "Thiết bị",
            3 => "Sản phẩm trí tuệ",
            _ => "Khác",
        };
    }
}
