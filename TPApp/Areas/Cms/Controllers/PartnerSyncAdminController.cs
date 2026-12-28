using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TPApp.BackgroundServices;
using TPApp.Configuration;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Services.PartnerSync;

namespace TPApp.Areas.Cms.Controllers
{
    /// <summary>
    /// Quản lý tích hợp: lấy tin từ sàn đối tác; tìm kiếm, xem, xuất bản và xóa tin nhận về.
    /// Không sửa ở đây vì nội dung theo sàn nguồn. Xuất bản, xóa dùng chung SanPhamCNTBController.
    /// </summary>
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class PartnerSyncAdminController : Controller
    {
        private const int LogFunctionId = 99; // Dùng 99 cho nhận tin từ sàn đối tác
        private const int PageSize = 20;

        private readonly AppDbContext _context;
        private readonly PartnerSyncOptions _options;
        private readonly PartnerSyncService _sync;
        private readonly PartnerSyncTrigger _trigger;
        private readonly IConfiguration _configuration;

        public PartnerSyncAdminController(AppDbContext context, IOptionsSnapshot<PartnerSyncOptions> options,
            PartnerSyncService sync, PartnerSyncTrigger trigger, IConfiguration configuration)
        {
            _context = context;
            _options = options.Value;
            _sync = sync;
            _trigger = trigger;
            _configuration = configuration;
        }

        public class IndexViewModel
        {
            public PartnerSyncOptions Options { get; set; } = null!;
            public PartnerSyncState? State { get; set; }
            public string? ConfigurationError { get; set; }
            public bool IsRunning { get; set; }
            public List<PartnerListing> Items { get; set; } = new();
            public Dictionary<int, string> Statuses { get; set; } = new();
            public string? Keyword { get; set; }
            public int? ProductType { get; set; }
            public int? StatusId { get; set; }
            /// <summary>"dup" = nghi trùng, "removed" = đã gỡ ở sàn nguồn.</summary>
            public string? Flag { get; set; }
            public int Page { get; set; }
            public int TotalPages { get; set; }
            public int TotalCount { get; set; }
        }

        public async Task<IActionResult> Index(string? keyword, int? productType, int? statusId, string? flag, int page = 1)
        {
            var query = _context.PartnerListings.AsNoTracking().Where(x => x.SiteId == _options.SiteId);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.SanPham.Name!.Contains(kw) || x.SanPham.Code!.Contains(kw) || x.OrganizationName!.Contains(kw));
            }
            if (productType.HasValue) query = query.Where(x => x.SanPham.ProductType == productType.Value);
            if (statusId.HasValue) query = query.Where(x => x.SanPham.StatusId == statusId.Value);
            if (flag == "dup") query = query.Where(x => x.DuplicateOfId != null);
            if (flag == "removed") query = query.Where(x => x.RemovedAt != null);

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            return View(new IndexViewModel
            {
                Options = _options,
                State = await _context.PartnerSyncStates.AsNoTracking().FirstOrDefaultAsync(x => x.SiteId == _options.SiteId),
                ConfigurationError = _sync.ConfigurationError,
                IsRunning = _trigger.IsBusy,
                Items = await query.Include(x => x.SanPham).OrderByDescending(x => x.Id)
                    .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(),
                Statuses = await _context.Statuses.AsNoTracking().OrderBy(x => x.StatusId)
                    .ToDictionaryAsync(x => x.StatusId, x => x.Title ?? ""),
                Keyword = keyword,
                ProductType = productType,
                StatusId = statusId,
                Flag = flag,
                Page = page,
                TotalPages = totalPages,
                TotalCount = total,
            });
        }

        /// <summary>Xem nội dung tin (chỉ đọc).</summary>
        public async Task<IActionResult> Preview(int id)
        {
            var listing = await _context.PartnerListings.AsNoTracking().Include(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.SanPhamId == id && x.SiteId == _options.SiteId);
            return listing == null ? NotFound() : PartialView("_Preview", listing);
        }

        /// <summary>Lấy tin ngay, chạy nền trong PartnerSyncWorker.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SyncNow(bool full = false)
        {
            if (_sync.ConfigurationError is { } error)
                return Json(new { success = false, message = error });
            if (!_trigger.TryRequest(full))
                return Json(new { success = false, message = "Đang lấy tin, vui lòng chờ lần chạy này xong." });

            _context.Logs.Add(new Log
            {
                FunctionID = LogFunctionId,
                ActTime = DateTime.Now,
                EventID = 2,
                Content = $"Lấy tin sàn đối tác ({(full ? "toàn bộ" : "phần thay đổi")})",
                ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserName = User.Identity?.Name,
                Domain = HttpContext.Request.Host.Value,
                LanguageId = 1,
                ParentId = 0,
                SiteId = int.TryParse(_configuration["AppSettings:SiteId"], out var id) ? id : 1,
            });
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã bắt đầu lấy tin. Tải lại trang sau ít phút để xem kết quả." });
        }
    }
}
