using Ganss.Xss;
using TPApp.Services.OpenApi;

namespace TPApp.Services.PartnerSync
{
    /// <summary>Làm sạch nội dung từ bên ngoài trước khi lưu (trang chi tiết in bằng Html.Raw).</summary>
    public static class PartnerHtml
    {
        private static readonly HtmlSanitizer Sanitizer = Create();

        private static HtmlSanitizer Create()
        {
            var s = new HtmlSanitizer();
            foreach (var tag in new[] { "form", "input", "button", "textarea", "select", "option" })
                s.AllowedTags.Remove(tag);
            // Không cho nội dung nhận về đè lên giao diện của sàn
            foreach (var css in new[] { "position", "z-index", "top", "left", "right", "bottom" })
                s.AllowedCssProperties.Remove(css);
            return s;
        }

        /// <summary>Lọc mã độc; đường dẫn tương đối được đổi thành tuyệt đối theo <paramref name="baseUrl"/>.</summary>
        public static string? Clean(string? html, string baseUrl) =>
            string.IsNullOrWhiteSpace(html) ? null : Sanitizer.Sanitize(html, baseUrl);

        /// <summary>Bỏ hết thẻ, cắt theo độ dài cột.</summary>
        public static string? Text(string? value, int maxLength)
        {
            var text = OpenDataLookupService.HtmlToText(value);
            return text == null || text.Length <= maxLength ? text : text[..maxLength];
        }

        /// <summary>Chỉ nhận http/https tuyệt đối (chặn javascript:, data:...).</summary>
        public static string? Url(string? value, int maxLength) =>
            Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            && uri.AbsoluteUri.Length <= maxLength
                ? uri.AbsoluteUri
                : null;
    }
}
