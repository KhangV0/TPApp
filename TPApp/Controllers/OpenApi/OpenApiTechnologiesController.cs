using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Controllers.OpenApi
{
    /// <summary>Công nghệ / Thiết bị / Sản phẩm trí tuệ đã duyệt trên sàn.</summary>
    [Route("api/v1/technologies")]
    [Authorize(Policy = OpenApiConstants.Policies.Technologies)]
    public class OpenApiTechnologiesController : OpenApiControllerBase
    {
        private const int PublishedStatus = 3;

        private readonly AppDbContext _context;
        private readonly OpenDataLookupService _lookup;

        public OpenApiTechnologiesController(AppDbContext context, OpenDataLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        /// <summary>Danh sách công nghệ / thiết bị / sản phẩm trí tuệ (sắp theo thời điểm cập nhật tăng dần).</summary>
        /// <param name="type">1 = Công nghệ, 2 = Thiết bị, 3 = Sản phẩm trí tuệ. Bỏ trống = tất cả.</param>
        /// <param name="categoryId">Lọc theo mã danh mục (xem /api/v1/categories).</param>
        /// <param name="keyword">Tìm theo tên.</param>
        /// <param name="updatedSince">Chỉ lấy bản ghi tạo mới / cập nhật từ thời điểm này (giờ VN, ISO 8601). Dùng cho đồng bộ hằng ngày.</param>
        /// <param name="page">Trang, bắt đầu từ 1.</param>
        /// <param name="pageSize">Số bản ghi mỗi trang (tối đa 100).</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<TechnologyDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<TechnologyDto>>> List(
            int? type, int? categoryId, string? keyword, DateTime? updatedSince, int page = 1, int pageSize = 50)
        {
            (page, pageSize) = NormalizePaging(page, pageSize);
            var serverTime = DateTime.Now;
            var since = ToServerTime(updatedSince);

            var query = Published();
            if (type.HasValue) query = query.Where(x => x.ProductType == type.Value);
            if (categoryId.HasValue)
                query = query.Where(x => _context.SanPhamCNTBCategories.Any(c => c.SanPhamCNTBId == x.ID && c.CatId == categoryId.Value));
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.Name != null && x.Name.Contains(kw));
            }
            if (since.HasValue) query = query.Where(x => (x.Modified ?? x.Created) >= since.Value);

            var total = await query.CountAsync();
            var rows = await query
                .OrderBy(x => x.Modified ?? x.Created).ThenBy(x => x.ID)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToListAsync();

            return Paged(await MapAsync(rows), page, pageSize, total, serverTime);
        }

        /// <summary>Chi tiết một công nghệ / thiết bị / sản phẩm trí tuệ.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TechnologyDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TechnologyDto>> Get(int id)
        {
            var row = await Published().FirstOrDefaultAsync(x => x.ID == id);
            if (row == null) return NotFoundProblem($"Không tìm thấy công nghệ/thiết bị id={id}.");
            return (await MapAsync(new List<SanPhamCNTB> { row }))[0];
        }

        // Không chia sẻ lại tin nhận từ sàn đối tác, tránh lặp vòng giữa các sàn.
        private IQueryable<SanPhamCNTB> Published() =>
            _context.SanPhamCNTBs.AsNoTracking()
                .Where(x => x.StatusId == PublishedStatus && x.LanguageId == LangId
                            && !_context.PartnerListings.Any(l => l.SanPhamId == x.ID));

        private async Task<IReadOnlyList<TechnologyDto>> MapAsync(List<SanPhamCNTB> rows)
        {
            if (rows.Count == 0) return Array.Empty<TechnologyDto>();

            var ids = rows.Select(x => x.ID).ToList();
            var catLinks = await _context.SanPhamCNTBCategories.AsNoTracking()
                .Where(c => ids.Contains(c.SanPhamCNTBId))
                .ToListAsync();

            var ncuIds = rows.Where(x => x.NCUId.HasValue).Select(x => x.NCUId!.Value).Distinct().ToList();
            var orgs = await _context.NhaCungUngs.AsNoTracking()
                .Where(x => ncuIds.Contains(x.CungUngId) && x.IsActivated == true)
                .Select(x => new { x.CungUngId, x.FullName })
                .ToDictionaryAsync(x => x.CungUngId, x => x.FullName);

            var categories = await _lookup.CategoriesAsync();
            var xuatXu = await _lookup.XuatXuAsync();
            var mucDo = await _lookup.MucDoAsync();

            return rows.Select(x => new TechnologyDto
            {
                Id = x.ID,
                Code = x.Code,
                Name = x.Name,
                ProductType = x.ProductType,
                ProductTypeName = OpenDataLookupService.ProductTypeName(x.ProductType),
                Categories = catLinks.Where(c => c.SanPhamCNTBId == x.ID && categories.ContainsKey(c.CatId))
                    .Select(c => new LookupItem(c.CatId, categories[c.CatId])).ToList(),
                MoTaNgan = x.MoTaNgan,
                MoTa = x.MoTa,
                MoTaText = OpenDataLookupService.HtmlToText(x.MoTa),
                ThongSo = x.ThongSo,
                UuDiem = x.UuDiem,
                XuatXu = x.XuatXuId.HasValue && xuatXu.TryGetValue(x.XuatXuId.Value, out var xx) ? xx : x.XuatXu,
                MucDo = x.MucDoId.HasValue && mucDo.TryGetValue(x.MucDoId.Value, out var md) ? md : null,
                TrlLevel = x.TRLLevel,
                TransferMethod = x.TransferMethod,
                DevelopmentStage = x.DevelopmentStage,
                TargetCustomer = x.TargetCustomer,
                CooperationType = x.CooperationType,
                CooperationGoal = x.CooperationGoal,
                SoBang = x.SoBang,
                NgayCapBang = x.NgayCapBang,
                CoQuanChuTri = x.CoQuanChuTri,
                ChungNhanISO = x.ChungNhanISO == true,
                ChungNhanQuatest = x.ChungNhanQuatest == true,
                ChungNhanKhac = x.ChungNhanKhac == true ? x.ChungNhanKhacText : null,
                ImageUrl = _lookup.AbsoluteUrl(x.QuyTrinhHinhAnh),
                BrochureUrl = _lookup.AbsoluteUrl(x.BrochureUrl),
                Organization = x.NCUId.HasValue && orgs.TryGetValue(x.NCUId.Value, out var orgName)
                    ? new OrganizationRef(x.NCUId.Value, orgName, _lookup.OrganizationUrl(x.NCUId.Value, orgName))
                    : null,
                DetailUrl = _lookup.TechnologyUrl(x.ID, x.ProductType, x.Name),
                PublishedDate = x.PublishedDate,
                Created = x.Created,
                Updated = x.Modified ?? x.Created,
            }).ToList();
        }
    }
}
