namespace TPApp.Services.PartnerSync
{
    /// <summary>Tên các Tham số hệ thống (SYS_PARAMETERS) của sàn đối tác: PARTNER_{tiền tố mã tin}_{khóa}.</summary>
    public static class PartnerParameters
    {
        public const string ApiBase = "API_BASE";
        public const string ClientId = "CLIENT_ID";
        public const string Secret = "SECRET";
        public const string Enabled = "ENABLED";
        public const string DailyHour = "DAILY_HOUR";
        public const string FullSyncDays = "FULL_SYNC_DAYS";
        public const string RequestsPerMinute = "REQUESTS_PER_MINUTE";

        public const string Mask = "********";

        public static string Name(string codePrefix, string key) => $"PARTNER_{codePrefix}_{key}";

        public static bool IsSecret(string? name) =>
            name != null
            && name.StartsWith("PARTNER_", StringComparison.OrdinalIgnoreCase)
            && name.EndsWith("_" + Secret, StringComparison.OrdinalIgnoreCase);

        /// <summary>Giá trị hiển thị trong CMS: che mật khẩu đối tác.</summary>
        public static string? Display(string? name, string? value) =>
            IsSecret(name) && !string.IsNullOrEmpty(value) ? Mask : value;
    }
}
