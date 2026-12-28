using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TPApp.Configuration;
using TPApp.Data;

namespace TPApp.Services.PartnerSync
{
    /// <summary>
    /// Áp Tham số hệ thống PARTNER_* lên cấu hình đọc từ appsettings.json.
    /// Tham số trống, sai định dạng hoặc đã tắt thì giữ giá trị cũ.
    /// Đọc thẳng DB, không qua cache của SystemParameterService, để vừa lưu xong là dùng được ngay.
    /// Cần DbContext nên chỉ dùng qua IOptionsSnapshot (theo scope), không dùng IOptions/IOptionsMonitor.
    /// </summary>
    public class PartnerSyncOptionsSetup : IConfigureOptions<PartnerSyncOptions>
    {
        private readonly AppDbContext _context;

        public PartnerSyncOptionsSetup(AppDbContext context) => _context = context;

        public void Configure(PartnerSyncOptions options)
        {
            var prefix = PartnerParameters.Name(options.CodePrefix, "");
            var values = _context.SystemParameters.AsNoTracking()
                .Where(x => x.Activated && x.Name.StartsWith(prefix))
                .OrderBy(x => x.ID).Select(x => new { x.Name, x.Val }).ToList()
                .GroupBy(x => x.Name[prefix.Length..].ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.First().Val?.Trim());

            string? Text(string key) => values.GetValueOrDefault(key) is { Length: > 0 } v ? v : null;
            int Number(string key, int min, int max, int current) =>
                int.TryParse(Text(key), out var n) && n >= min && n <= max ? n : current;

            options.BaseUrl = Text(PartnerParameters.ApiBase) ?? options.BaseUrl;
            options.ClientId = Text(PartnerParameters.ClientId) ?? options.ClientId;
            options.ClientSecret = Text(PartnerParameters.Secret) ?? options.ClientSecret;
            if (Text(PartnerParameters.Enabled) is { } enabled)
                options.Enabled = enabled.ToLowerInvariant() is "1" or "true" or "yes";
            options.DailyHour = Number(PartnerParameters.DailyHour, 0, 23, options.DailyHour);
            options.FullSyncIntervalDays = Number(PartnerParameters.FullSyncDays, 1, 365, options.FullSyncIntervalDays);
            options.RequestsPerMinute = Number(PartnerParameters.RequestsPerMinute, 1, 10_000, options.RequestsPerMinute);
        }
    }
}
