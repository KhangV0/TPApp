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
        private readonly PartnerApiClient _api;
        private readonly PartnerSyncTrigger _trigger;
        private readonly IConfiguration _configuration;

        public PartnerSyncAdminController(AppDbContext context, IOptionsSnapshot<PartnerSyncOptions> options,
            PartnerSyncService sync, PartnerApiClient api, PartnerSyncTrigger trigger, IConfiguration configuration)
        {
            _context = context;
            _options = options.Value;
            _sync = sync;
            _api = api;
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

            await WriteLog($"Lấy tin sàn đối tác ({(full ? "toàn bộ" : "phần thay đổi")})");
            return Json(new { success = true, message = "Đã bắt đầu lấy tin. Tải lại trang sau ít phút để xem kết quả." });
        }

        /// <summary>Lưu thông tin kết nối. Để trống mật khẩu = giữ mật khẩu cũ.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSettings(string? baseUrl, string? clientId, string? clientSecret, bool enabled, int dailyHour)
        {
            baseUrl = baseUrl?.Trim().TrimEnd('/');
            clientId = clientId?.Trim();
            clientSecret = clientSecret?.Trim();

            if (!PartnerSyncOptions.IsValidBaseUrl(baseUrl) || baseUrl!.Length > 500)
                return Json(new { success = false, message = "Địa chỉ API phải bắt đầu bằng https://." });
            if (string.IsNullOrEmpty(clientId) || clientId.Length > 200)
                return Json(new { success = false, message = "Vui lòng nhập mã kết nối (client_id)." });
            if (clientSecret?.Length > 500)
                return Json(new { success = false, message = "Mật khẩu kết nối quá dài." });
            if (dailyHour is < 0 or > 23)
                return Json(new { success = false, message = "Giờ lấy tin phải từ 0 đến 23." });

            var urlChanged = !string.Equals(baseUrl, _options.BaseUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
            if (string.IsNullOrEmpty(clientSecret))
            {
                if (string.IsNullOrEmpty(_options.ClientSecret))
                    return Json(new { success = false, message = "Vui lòng nhập mật khẩu kết nối (client_secret)." });
                // Không gửi mật khẩu cũ sang một địa chỉ mới.
                if (urlChanged)
                    return Json(new { success = false, message = "Đổi địa chỉ API thì phải nhập lại mật khẩu kết nối." });
            }

            var values = new Dictionary<string, string>
            {
                [PartnerParameters.ApiBase] = baseUrl,
                [PartnerParameters.ClientId] = clientId,
                [PartnerParameters.Enabled] = enabled ? "1" : "0",
                [PartnerParameters.DailyHour] = dailyHour.ToString(),
            };
            if (!string.IsNullOrEmpty(clientSecret)) values[PartnerParameters.Secret] = clientSecret;
            await SaveParametersAsync(values);

            if (urlChanged)
            {
                // Mốc cũ thuộc địa chỉ cũ: lần sau lấy lại toàn bộ.
                var state = await _context.PartnerSyncStates.FirstOrDefaultAsync(x => x.SiteId == _options.SiteId);
                if (state != null) state.LastServerTime = null;
            }
            await WriteLog($"Khai báo kết nối {_options.SiteName}: {baseUrl}, lịch hằng ngày {(enabled ? $"bật, {dailyHour} giờ" : "tắt")}");
            return Json(new { success = true, message = "Đã lưu thông tin kết nối." });
        }

        /// <summary>Gọi thử API bằng thông tin đã lưu, không ghi dữ liệu.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TestConnection()
        {
            if (_sync.ConfigurationError is { } error)
                return Json(new { success = false, message = error });

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(HttpContext.RequestAborted);
            timeout.CancelAfter(TimeSpan.FromSeconds(20));
            try
            {
                var page = await _api.GetPageAsync(1, 1, null, timeout.Token);
                return Json(new { success = true, message = $"Kết nối thành công với {_options.SiteName}. Có {page.Total:N0} tin công nghệ." });
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
            {
                var reason = ex switch
                {
                    OperationCanceledException => "Sàn đối tác không trả lời.",
                    System.Text.Json.JsonException => "Địa chỉ API trả về nội dung không đúng định dạng.",
                    _ => ex.Message,
                };
                return Json(new { success = false, message = "Chưa kết nối được. " + reason });
            }
        }

        /// <summary>Ghi vào Tham số hệ thống; nơi gọi tự SaveChanges.</summary>
        private async Task SaveParametersAsync(Dictionary<string, string> values)
        {
            var names = values.Keys.ToDictionary(k => PartnerParameters.Name(_options.CodePrefix, k));
            var rows = await _context.SystemParameters.Where(x => names.Keys.Contains(x.Name)).OrderBy(x => x.ID).ToListAsync();
            foreach (var (name, key) in names)
            {
                // Cùng dòng mà PartnerSyncOptionsSetup sẽ đọc.
                var row = rows.FirstOrDefault(x => x.Name == name && x.Activated) ?? rows.FirstOrDefault(x => x.Name == name);
                if (row == null)
                {
                    row = new SystemParameter
                    {
                        Name = name,
                        Description = $"Kết nối {_options.SiteName}",
                        Domain = "techport",
                        IsSystem = true,
                        LanguageId = 1,
                        ParentId = 0,
                        SiteId = MainSiteId,
                    };
                    _context.SystemParameters.Add(row);
                }
                row.Val = values[key];
                row.Activated = true;
            }
        }

        private int MainSiteId => int.TryParse(_configuration["AppSettings:SiteId"], out var id) ? id : 1;

        private async Task WriteLog(string content)
        {
            _context.Logs.Add(new Log
            {
                FunctionID = LogFunctionId,
                ActTime = DateTime.Now,
                EventID = 2,
                Content = content,
                ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserName = User.Identity?.Name,
                Domain = HttpContext.Request.Host.Value,
                LanguageId = 1,
                ParentId = 0,
                SiteId = MainSiteId,
            });
            await _context.SaveChangesAsync();
        }
    }
}
