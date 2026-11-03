using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPApp.Entities
{
    /// <summary>Nhật ký từng request gọi vào Open Data API (/api/v1).</summary>
    [Table("ApiRequestLogs")]
    public class ApiRequestLog
    {
        [Key]
        public long Id { get; set; }

        public int? ApiClientId { get; set; }

        [MaxLength(10)]
        public string Method { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Path { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? QueryString { get; set; }

        public int StatusCode { get; set; }

        public int DurationMs { get; set; }

        [MaxLength(64)]
        public string? ClientIp { get; set; }

        public DateTime Created { get; set; }
    }
}
