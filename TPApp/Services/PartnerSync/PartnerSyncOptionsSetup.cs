using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TPApp.Configuration;
using TPApp.Data;

namespace TPApp.Services.PartnerSync
{
    /// <summary>
    /// Áp thông tin kết nối khai báo trong CMS lên cấu hình đọc từ appsettings.json.
    /// Cần DbContext nên chỉ dùng qua IOptionsSnapshot (theo scope), không dùng IOptions/IOptionsMonitor.
    /// </summary>
    public class PartnerSyncOptionsSetup : IConfigureOptions<PartnerSyncOptions>
    {
        private readonly AppDbContext _context;

        public PartnerSyncOptionsSetup(AppDbContext context) => _context = context;

        public void Configure(PartnerSyncOptions options)
        {
            var setting = _context.PartnerSettings.AsNoTracking().FirstOrDefault(x => x.SiteId == options.SiteId);
            if (setting == null) return;

            options.BaseUrl = setting.BaseUrl;
            options.ClientId = setting.ClientId;
            if (!string.IsNullOrEmpty(setting.ClientSecret)) options.ClientSecret = setting.ClientSecret;
            options.Enabled = setting.Enabled;
            options.DailyHour = setting.DailyHour;
        }
    }
}
