using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Controllers.OpenApi
{
    /// <summary>Nhà cung ứng công nghệ đang hoạt động trên sàn.</summary>
    [Route("api/v1/organizations")]
    [Authorize(Policy = OpenApiConstants.Policies.Organizations)]
    public class OpenApiOrganizationsController : OpenApiControllerBase
    {
        private readonly AppDbContext _context;
        private readonly OpenDataLookupService _lookup;

        public OpenApiOrganizationsController(AppDbContext context, OpenDataLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        /// <summary>Danh sách nhà cung ứng (sắp theo thời điểm cập nhật tăng dần).</summary>
        /// <param name="linhVucId">Lọc theo mã lĩnh vực (xem /api/v1/categories).</param>
        /// <param name="keyword">Tìm theo tên.</param>
        /// <param name="updatedSince">Chỉ lấy bản ghi tạo mới / cập nhật từ thời điểm này (giờ VN, ISO 8601).</param>
        /// <param name="page">Trang, bắt đầu từ 1.</param>
        /// <param name="pageSize">Số bản ghi mỗi trang (tối đa 100).</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<OrganizationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<OrganizationDto>>> List(
            int? linhVucId, string? keyword, DateTime? updatedSince, int page = 1, int pageSize = 50)
        {
            (page, pageSize) = NormalizePaging(page, pageSize);
            var serverTime = DateTime.Now;
            var since = ToServerTime(updatedSince);

            var query = Active();
            if (linhVucId.HasValue)
            {
                // LinhVucId lưu dạng "12;15;20"
                var token = ";" + linhVucId.Value + ";";
                query = query.Where(x => x.LinhVucId != null && (";" + x.LinhVucId + ";").Contains(token));
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.FullName != null && x.FullName.Contains(kw));
            }
            if (since.HasValue) query = query.Where(x => (x.Modified ?? x.Created) >= since.Value);

            var total = await query.CountAsync();
            var rows = await query
                .OrderBy(x => x.Modified ?? x.Created).ThenBy(x => x.CungUngId)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync();

            return Paged(await MapAsync(rows), page, pageSize, total, serverTime);
        }

        /// <summary>Chi tiết một nhà cung ứng.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(OrganizationDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrganizationDto>> Get(int id)
        {
            var row = await Active().FirstOrDefaultAsync(x => x.CungUngId == id);
            if (row == null) return NotFoundProblem($"Không tìm thấy nhà cung ứng id={id}.");
            return (await MapAsync(new List<NhaCungUng> { row }))[0];
        }

        private IQueryable<NhaCungUng> Active() =>
            _context.NhaCungUngs.AsNoTracking()
                .Where(x => x.IsActivated == true && x.LanguageId == LangId);

        private async Task<IReadOnlyList<OrganizationDto>> MapAsync(List<NhaCungUng> rows)
        {
            var categories = await _lookup.CategoriesAsync();

            return rows.Select(x => new OrganizationDto
            {
                Id = x.CungUngId,
                FullName = x.FullName,
                TenVietTat = x.TenVietTat,
                LoaiHinhToChuc = OpenApiConstants.SplitList(x.LoaiHinhToChuc).ToList(),
                LinhVuc = OpenDataLookupService.ResolveIds(x.LinhVucId, categories),
                DichVu = OpenDataLookupService.ResolveIds(x.DichVu, categories),
                ChucNangChinh = x.ChucNangChinh,
                ChucNangChinhText = OpenDataLookupService.HtmlToText(x.ChucNangChinh),
                SanPham = x.SanPham,
                Website = x.Website,
                LogoUrl = _lookup.AbsoluteUrl(x.Logo ?? x.HinhDaiDien),
                VideoUrl = x.VideoUrl,
                DetailUrl = _lookup.OrganizationUrl(x.CungUngId, x.FullName),
                Created = x.Created,
                Updated = x.Modified ?? x.Created,
            }).ToList();
        }
    }
}
