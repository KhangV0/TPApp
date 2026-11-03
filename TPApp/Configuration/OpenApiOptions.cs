namespace TPApp.Configuration
{
    /// <summary>
    /// Configuration for the Open Data API (/api/v1) cấp cho bên thứ 3.
    /// Bind from appsettings.json section "OpenApi" — KHÔNG bắt buộc, thiếu thì dùng mặc định.
    /// </summary>
    public class OpenApiOptions
    {
        public const string SectionName = "OpenApi";

        /// <summary>Kích thước trang tối đa cho các API danh sách. Default: 100.</summary>
        public int MaxPageSize { get; set; } = 100;
    }
}
