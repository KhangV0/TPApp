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

    /// <summary>Tin đối tác đã xóa trong CMS. Giữ lại ID gốc để lần đồng bộ sau không lấy về nữa.</summary>
    [Table("PartnerDeletedListings")]
    public class PartnerDeletedListing
    {
        public int SiteId { get; set; }
        public int SourceId { get; set; }

        [MaxLength(200)]
        public string? Name { get; set; }

        public DateTime DeletedAt { get; set; }

        [MaxLength(100)]
        public string? DeletedBy { get; set; }
    }

    /// <summary>Thông tin kết nối API của sàn đối tác, khai báo trong CMS.</summary>
    [Table("PartnerSettings")]
    public class PartnerSetting
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SiteId { get; set; }

        [MaxLength(500)]
        public string BaseUrl { get; set; } = "";

        [MaxLength(200)]
        public string? ClientId { get; set; }

        /// <summary>Phải gửi nguyên bản cho sàn đối tác nên không băm được. Không trả giá trị này ra giao diện hay nhật ký.</summary>
        [MaxLength(500)]
        public string? ClientSecret { get; set; }

        public bool Enabled { get; set; }
        public int DailyHour { get; set; }
        public DateTime Modified { get; set; }

        [MaxLength(100)]
        public string? Modifier { get; set; }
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
