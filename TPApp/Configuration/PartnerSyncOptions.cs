namespace TPApp.Configuration
{
    /// <summary>
    /// Nhận tin từ sàn đối tác (Sàn Cần Thơ). Section "PartnerSync" trong appsettings.json của máy chủ;
    /// phần khai báo trong CMS (bảng PartnerSettings) được ưu tiên hơn, xem PartnerSyncOptionsSetup.
    /// KHÔNG ghi ClientSecret vào mã nguồn.
    /// </summary>
    public class PartnerSyncOptions
    {
        public const string SectionName = "PartnerSync";

        /// <summary>Bật lịch lấy tin hằng ngày. Tắt thì vẫn chạy tay được trong CMS.</summary>
        public bool Enabled { get; set; }

        /// <summary>SiteId của sàn đối tác trong bảng RootSite (1 = site chính).</summary>
        public int SiteId { get; set; } = 15;

        public string SiteName { get; set; } = "Sàn Cần Thơ";

        /// <summary>Tiền tố mã tin, ví dụ CT-000123.</summary>
        public string CodePrefix { get; set; } = "CT";

        public string BaseUrl { get; set; } = "https://mekongx.vn/api/v1";
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }

        /// <summary>Giờ bắt đầu chạy hằng ngày (0–23, giờ máy chủ).</summary>
        public int DailyHour { get; set; } = 2;

        /// <summary>Số ngày giữa 2 lần lấy lại toàn bộ để bổ sung tin sót và ẩn tin đã gỡ.</summary>
        public int FullSyncIntervalDays { get; set; } = 7;

        /// <summary>Giữ dưới giới hạn của tài khoản API (mặc định 60 lượt/phút).</summary>
        public int RequestsPerMinute { get; set; } = 50;

        /// <summary>Lý do chưa gọi được API; null = cấu hình hợp lệ.</summary>
        public string? Validate(int mainSiteId)
        {
            if (string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ClientSecret))
                return $"Chưa kết nối với {SiteName}";
            if (!IsValidBaseUrl(BaseUrl))
                return "Địa chỉ API phải bắt đầu bằng https://.";
            if (SiteId == mainSiteId)
                return "PartnerSync:SiteId trùng với SiteId của site chính.";
            return null;
        }

        /// <summary>Mật khẩu gửi kèm mỗi request nên bắt buộc HTTPS (trừ máy phát triển).</summary>
        public static bool IsValidBaseUrl(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback));
    }
}
