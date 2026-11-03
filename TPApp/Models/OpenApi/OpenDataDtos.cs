namespace TPApp.Models.OpenApi
{
    // ─────────────────────────────────────────────────────────────────────
    // DTO công khai của Open Data API. CHỈ chứa các trường được phép chia sẻ —
    // không trả SĐT, email, ngày sinh, địa chỉ cá nhân, người đại diện, MST, giá.
    // Thêm trường mới vào đây phải cân nhắc NĐ 13/2023 về bảo vệ dữ liệu cá nhân.
    // ─────────────────────────────────────────────────────────────────────

    /// <summary>Kết quả phân trang.</summary>
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Data { get; set; } = Array.Empty<T>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public bool HasMore { get; set; }
        /// <summary>Giờ máy chủ (UTC+7) lúc truy vấn — dùng làm updatedSince cho lần đồng bộ kế tiếp.</summary>
        public DateTime ServerTime { get; set; }
    }

    /// <summary>Cặp mã – tên (danh mục, lĩnh vực, ...).</summary>
    public record LookupItem(int Id, string? Title);

    /// <summary>Tham chiếu ngắn tới một nhà cung ứng.</summary>
    public record OrganizationRef(int Id, string? Name, string DetailUrl);

    /// <summary>Công nghệ / Thiết bị / Sản phẩm trí tuệ.</summary>
    public class TechnologyDto
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        /// <summary>1 = Công nghệ, 2 = Thiết bị, 3 = Sản phẩm trí tuệ</summary>
        public int ProductType { get; set; }
        public string ProductTypeName { get; set; } = string.Empty;
        public IReadOnlyList<LookupItem> Categories { get; set; } = Array.Empty<LookupItem>();
        public string? MoTaNgan { get; set; }
        /// <summary>Mô tả (HTML).</summary>
        public string? MoTa { get; set; }
        /// <summary>Mô tả dạng text thuần (đã bỏ thẻ HTML).</summary>
        public string? MoTaText { get; set; }
        /// <summary>Thông số kỹ thuật (HTML).</summary>
        public string? ThongSo { get; set; }
        /// <summary>Ưu điểm (HTML).</summary>
        public string? UuDiem { get; set; }
        public string? XuatXu { get; set; }
        public string? MucDo { get; set; }
        public int? TrlLevel { get; set; }
        public string? TransferMethod { get; set; }
        public string? DevelopmentStage { get; set; }
        public string? TargetCustomer { get; set; }
        public string? CooperationType { get; set; }
        public string? CooperationGoal { get; set; }
        public string? SoBang { get; set; }
        public DateTime? NgayCapBang { get; set; }
        public string? CoQuanChuTri { get; set; }
        public bool ChungNhanISO { get; set; }
        public bool ChungNhanQuatest { get; set; }
        public string? ChungNhanKhac { get; set; }
        public string? ImageUrl { get; set; }
        public string? BrochureUrl { get; set; }
        public OrganizationRef? Organization { get; set; }
        public string DetailUrl { get; set; } = string.Empty;
        public DateTime? PublishedDate { get; set; }
        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }
    }

    /// <summary>Nhà cung ứng công nghệ.</summary>
    public class OrganizationDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? TenVietTat { get; set; }
        /// <summary>Mã loại hình tổ chức, ví dụ: VienNC, TruongDH, DNKHCN.</summary>
        public IReadOnlyList<string> LoaiHinhToChuc { get; set; } = Array.Empty<string>();
        public IReadOnlyList<LookupItem> LinhVuc { get; set; } = Array.Empty<LookupItem>();
        public IReadOnlyList<LookupItem> DichVu { get; set; } = Array.Empty<LookupItem>();
        /// <summary>Chức năng chính (HTML).</summary>
        public string? ChucNangChinh { get; set; }
        public string? ChucNangChinhText { get; set; }
        /// <summary>Sản phẩm (HTML).</summary>
        public string? SanPham { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string DetailUrl { get; set; } = string.Empty;
        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }
    }

    /// <summary>Chuyên gia / nhà tư vấn khoa học công nghệ.</summary>
    public class ExpertDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? HocHam { get; set; }
        public string? CoQuan { get; set; }
        public string? ChucVu { get; set; }
        public IReadOnlyList<LookupItem> LinhVuc { get; set; } = Array.Empty<LookupItem>();
        public IReadOnlyList<LookupItem> DichVu { get; set; } = Array.Empty<LookupItem>();
        /// <summary>Kết quả nghiên cứu (HTML).</summary>
        public string? KetQuaNghienCuu { get; set; }
        public string? KetQuaNghienCuuText { get; set; }
        public int? HIndex { get; set; }
        public int? TongTrichDan { get; set; }
        /// <summary>Mã định danh khoa học (ORCID, Google Scholar, ResearchGate...).</summary>
        public string? MaDinhDanh { get; set; }
        public string? HiepHoiKhoaHoc { get; set; }
        public string? ImageUrl { get; set; }
        public string DetailUrl { get; set; } = string.Empty;
        public DateTime? Created { get; set; }
        public DateTime? Updated { get; set; }
    }

    /// <summary>Danh mục / lĩnh vực.</summary>
    public record CategoryDto(int Id, string? Title, int? ParentId);
}
