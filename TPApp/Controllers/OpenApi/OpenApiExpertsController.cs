using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Controllers.OpenApi
{
    /// <summary>Chuyên gia / nhà tư vấn KH&amp;CN đã duyệt trên sàn (không gồm thông tin liên hệ cá nhân).</summary>
    [Route("api/v1/experts")]
    [Authorize(Policy = OpenApiConstants.Policies.Experts)]
    public class OpenApiExpertsController : OpenApiControllerBase
    {
        private const int PublishedStatus = 3;

        private readonly AppDbContext _context;
        private readonly OpenDataLookupService _lookup;

        public OpenApiExpertsController(AppDbContext context, OpenDataLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        /// <summary>Danh sách chuyên gia (sắp theo thời điểm cập nhật tăng dần).</summary>
        /// <param name="linhVucId">Lọc theo mã lĩnh vực (xem /api/v1/categories).</param>
        /// <param name="keyword">Tìm theo họ tên.</param>
        /// <param name="updatedSince">Chỉ lấy bản ghi tạo mới / cập nhật từ thời điểm này (giờ VN, ISO 8601).</param>
        /// <param name="page">Trang, bắt đầu từ 1.</param>
        /// <param name="pageSize">Số bản ghi mỗi trang (tối đa 100).</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ExpertDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ExpertDto>>> List(
            int? linhVucId, string? keyword, DateTime? updatedSince, int page = 1, int pageSize = 50)
        {
            (page, pageSize) = NormalizePaging(page, pageSize);
            var serverTime = DateTime.Now;
            var since = ToServerTime(updatedSince);

            var query = Published();
            if (linhVucId.HasValue)
            {
                var token = ";" + linhVucId.Value + ";";
                query = query.Where(x => x.LinhVucId != null && (";" + x.LinhVucId + ";").Contains(token));
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.FullName.Contains(kw));
            }
            if (since.HasValue) query = query.Where(x => (x.Modified ?? x.Created) >= since.Value);

            var total = await query.CountAsync();
            var rows = await query
                .OrderBy(x => x.Modified ?? x.Created).ThenBy(x => x.TuVanId)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync();

            return Paged(await MapAsync(rows), page, pageSize, total, serverTime);
        }

        /// <summary>Chi tiết một chuyên gia.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ExpertDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExpertDto>> Get(int id)
        {
            var row = await Published().FirstOrDefaultAsync(x => x.TuVanId == id);
            if (row == null) return NotFoundProblem($"Không tìm thấy chuyên gia id={id}.");
            return (await MapAsync(new List<NhaTuVan> { row }))[0];
        }

        private IQueryable<NhaTuVan> Published() =>
            _context.NhaTuVans.AsNoTracking()
                .Where(x => x.StatusId == PublishedStatus && x.LanguageId == LangId);

        private async Task<IReadOnlyList<ExpertDto>> MapAsync(List<NhaTuVan> rows)
        {
            var categories = await _lookup.CategoriesAsync();

            return rows.Select(x => new ExpertDto
            {
                Id = x.TuVanId,
                FullName = x.FullName,
                HocHam = x.HocHam,
                CoQuan = x.CoQuan,
                ChucVu = x.ChucVu,
                LinhVuc = OpenDataLookupService.ResolveIds(x.LinhVucId, categories),
                DichVu = OpenDataLookupService.ResolveIds(x.DichVu, categories),
                KetQuaNghienCuu = x.KetQuaNghienCuu,
                KetQuaNghienCuuText = OpenDataLookupService.HtmlToText(x.KetQuaNghienCuu),
                HIndex = x.HIndex,
                TongTrichDan = x.TongTrichDan,
                MaDinhDanh = x.MaDinhDanh,
                HiepHoiKhoaHoc = x.HiepHoiKhoaHoc,
                ImageUrl = _lookup.AbsoluteUrl(x.HinhDaiDien),
                DetailUrl = _lookup.ExpertUrl(x.TuVanId, x.FullName),
                Created = x.Created,
                Updated = x.Modified ?? x.Created,
            }).ToList();
        }
    }
}
