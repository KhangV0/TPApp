using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPApp.Entities
{
    /// <summary>
    /// Tài khoản hệ thống bên thứ 3 được cấp quyền gọi Open Data API (/api/v1).
    /// Secret chỉ lưu dạng hash; secret gốc hiển thị đúng 1 lần khi tạo / đổi.
    /// </summary>
    [Table("ApiClients")]
    public class ApiClient
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(64)]
        public string ClientId { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string SecretHash { get; set; } = string.Empty;

        /// <summary>Semicolon-separated: "technologies;organizations;experts"</summary>
        [Required, MaxLength(500)]
        public string Scopes { get; set; } = string.Empty;

        /// <summary>Semicolon-separated IPs; NULL/empty = cho phép mọi IP.</summary>
        [MaxLength(1000)]
        public string? AllowedIps { get; set; }

        public int RateLimitPerMinute { get; set; } = 60;

        public bool IsActive { get; set; } = true;

        public DateTime? ExpiresAt { get; set; }

        public DateTime? LastUsedAt { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

        public DateTime Created { get; set; }

        [MaxLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? Modified { get; set; }

        [MaxLength(50)]
        public string? Modifier { get; set; }
    }
}
