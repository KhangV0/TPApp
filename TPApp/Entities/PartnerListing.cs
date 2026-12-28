using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPApp.Entities
{
    /// <summary>
    /// Tin nhận từ sàn đối tác. Nội dung nằm ở SanPhamCNTB (SiteId của sàn đối tác);
    /// bảng này giữ ID gốc bên sàn nguồn. Trạng thái duyệt dùng chung SanPhamCNTB.StatusId.
    /// </summary>
    [Table("PartnerListings")]
    public class PartnerListing
    {
        [Key]
        public int Id { get; set; }

        public int SiteId { get; set; }

        /// <summary>ID bên sàn nguồn — KHÔNG phải ID trong SanPhamCNTB của sàn này.</summary>
        public int SourceId { get; set; }

        public int SanPhamId { get; set; }

        [ForeignKey(nameof(SanPhamId))]
        public SanPhamCNTB SanPham { get; set; } = null!;

        [MaxLength(1000)]
        public string? SourceUrl { get; set; }

        [MaxLength(1000)]
        public string? SourceCategories { get; set; }

        [MaxLength(500)]
        public string? OrganizationName { get; set; }

        public DateTime? SourceUpdated { get; set; }

        [Required, MaxLength(64)]
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>Sản phẩm đang xuất bản của site chính có cùng tên (nghi trùng).</summary>
        public int? DuplicateOfId { get; set; }

        /// <summary>Thời điểm phát hiện tin đã gỡ bên sàn nguồn.</summary>
        public DateTime? RemovedAt { get; set; }

        public DateTime FirstSyncedAt { get; set; }

        public DateTime LastSeenAt { get; set; }
    }

    /// <summary>Mốc đồng bộ của từng sàn đối tác.</summary>
    [Table("PartnerSyncStates")]
    public class PartnerSyncState
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SiteId { get; set; }

        /// <summary>serverTime của trang đầu ở lần đồng bộ thành công gần nhất → updatedSince lần sau.</summary>
        public DateTime? LastServerTime { get; set; }
        public DateTime? LastFullSyncAt { get; set; }
        public DateTime? LastAttemptAt { get; set; }
        public DateTime? LastSuccessAt { get; set; }

        [MaxLength(1000)]
        public string? LastMessage { get; set; }
    }
}
