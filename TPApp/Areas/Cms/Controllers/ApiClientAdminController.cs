using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Interfaces;
using TPApp.Services.OpenApi;

namespace TPApp.Areas.Cms.Controllers
{
    /// <summary>
    /// Quản lý tài khoản Open Data API (/api/v1) cấp cho bên thứ 3
    /// (Thỏa thuận hợp tác liên kết dữ liệu Sàn giao dịch công nghệ).
    /// </summary>
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class ApiClientAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IApiClientService _clients;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 98; // Dùng 98 cho Open Data API clients

        public ApiClientAdminController(AppDbContext context, IApiClientService clients, IConfiguration configuration)
        {
            _context = context;
            _clients = clients;
            _configuration = configuration;
        }

        public class ApiClientFormModel
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public List<string> Scopes { get; set; } = new();
            public string? AllowedIps { get; set; }
            public int RateLimitPerMinute { get; set; } = 60;
            public DateTime? ExpiresAt { get; set; }
            public string? Note { get; set; }
            // Checkbox bỏ chọn sẽ không gửi giá trị → mặc định phải là false
            public bool IsActive { get; set; }
        }

        public class ApiClientRow
        {
            public ApiClient Client { get; set; } = null!;
            public int Requests7d { get; set; }
            public int Errors7d { get; set; }
        }

        private int GetSiteId() =>
            int.TryParse(_configuration["AppSettings:SiteId"], out var id) ? id : 1;

        private async Task WriteLog(int eventId, string content)
        {
            _context.Logs.Add(new Log
            {
                FunctionID = LogFunctionId,
                ActTime = DateTime.Now,
                EventID = eventId,
                Content = content,
                ClientIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserName = User.Identity?.Name,
                Domain = HttpContext.Request.Host.Value,
                LanguageId = 1,
                ParentId = 0,
                SiteId = GetSiteId()
            });
            await _context.SaveChangesAsync();
        }

        public async Task<IActionResult> Index(string? keyword)
        {
            var query = _context.ApiClients.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(x => x.Name.Contains(kw) || x.ClientId.Contains(kw));
            }
            var clients = await query.OrderByDescending(x => x.Id).ToListAsync();

            var since = DateTime.Now.AddDays(-7);
            var stats = await _context.ApiRequestLogs.AsNoTracking()
                .Where(x => x.Created >= since && x.ApiClientId != null)
                .GroupBy(x => x.ApiClientId!.Value)
                .Select(g => new { Id = g.Key, Total = g.Count(), Errors = g.Count(x => x.StatusCode >= 400) })
                .ToDictionaryAsync(x => x.Id);

            ViewBag.Keyword = keyword;
            ViewBag.ApiBaseUrl = $"{Request.Scheme}://{Request.Host}/api/v1";
            ViewBag.DocsUrl = $"{Request.Scheme}://{Request.Host}/api/docs";

            return View(clients.Select(c => new ApiClientRow
            {
                Client = c,
                Requests7d = stats.TryGetValue(c.Id, out var s) ? s.Total : 0,
                Errors7d = stats.TryGetValue(c.Id, out var e) ? e.Errors : 0,
            }).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _context.ApiClients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return Json(new
            {
                c.Id, c.Name, c.ClientId,
                Scopes = OpenApiConstants.SplitList(c.Scopes),
                c.AllowedIps, c.RateLimitPerMinute,
                ExpiresAt = c.ExpiresAt?.ToString("yyyy-MM-dd"),
                c.Note, c.IsActive,
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ApiClientFormModel model)
        {
            var name = model.Name?.Trim();
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "Vui lòng nhập tên đơn vị." });

            var scopes = model.Scopes.Where(s => OpenApiConstants.Scopes.All.Contains(s)).Distinct().ToList();
            if (scopes.Count == 0)
                return Json(new { success = false, message = "Chọn ít nhất 1 nhóm dữ liệu được phép truy cập." });

            var ips = OpenApiConstants.SplitList(model.AllowedIps).ToList();
            var badIp = ips.FirstOrDefault(ip => !IPAddress.TryParse(ip, out _));
            if (badIp != null)
                return Json(new { success = false, message = $"IP không hợp lệ: {badIp}" });

            if (model.RateLimitPerMinute < 1 || model.RateLimitPerMinute > 10_000)
                return Json(new { success = false, message = "Giới hạn request/phút phải từ 1 đến 10000." });

            var scopeStr = string.Join(';', scopes);
            var ipStr = ips.Count == 0 ? null : string.Join(';', ips);
            // Hạn dùng tính hết ngày được chọn
            var expiresAt = model.ExpiresAt?.Date.AddDays(1).AddSeconds(-1);

            try
            {
                if (model.Id == 0)
                {
                    var (client, secret) = await _clients.CreateAsync(new ApiClient
                    {
                        Name = name,
                        Scopes = scopeStr,
                        AllowedIps = ipStr,
                        RateLimitPerMinute = model.RateLimitPerMinute,
                        ExpiresAt = expiresAt,
                        Note = model.Note?.Trim(),
                        IsActive = model.IsActive,
                    }, User.Identity?.Name);
                    await WriteLog(1, $"Create API_CLIENT: {client.Name} ({client.ClientId})");

                    return Json(new
                    {
                        success = true,
                        message = "Đã tạo tài khoản API.",
                        clientId = client.ClientId,
                        clientSecret = secret,
                    });
                }

                var entity = await _context.ApiClients.FindAsync(model.Id);
                if (entity == null)
                    return Json(new { success = false, message = "Không tìm thấy tài khoản API." });

                entity.Name = name;
                entity.Scopes = scopeStr;
                entity.AllowedIps = ipStr;
                entity.RateLimitPerMinute = model.RateLimitPerMinute;
                entity.ExpiresAt = expiresAt;
                entity.Note = model.Note?.Trim();
                entity.IsActive = model.IsActive;
                entity.Modified = DateTime.Now;
                entity.Modifier = User.Identity?.Name;
                await _context.SaveChangesAsync();
                _clients.InvalidateCache(entity.ClientId);
                await WriteLog(2, $"Update API_CLIENT: {entity.Name} ({entity.ClientId})");

                return Json(new { success = true, message = "Cập nhật tài khoản API thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var entity = await _context.ApiClients.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy tài khoản API." });

            entity.IsActive = !entity.IsActive;
            entity.Modified = DateTime.Now;
            entity.Modifier = User.Identity?.Name;
            await _context.SaveChangesAsync();
            _clients.InvalidateCache(entity.ClientId);

            await WriteLog(2, $"ToggleActive API_CLIENT: {entity.ClientId} -> {entity.IsActive}");

            var statusStr = entity.IsActive ? "mở khóa" : "khóa";
            return Json(new { success = true, message = $"Đã {statusStr} tài khoản {entity.Name}." });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RotateSecret(int id)
        {
            var secret = await _clients.RotateSecretAsync(id, User.Identity?.Name);
            if (secret == null)
                return Json(new { success = false, message = "Không tìm thấy tài khoản API." });

            var clientId = await _context.ApiClients.Where(x => x.Id == id).Select(x => x.ClientId).FirstAsync();
            await WriteLog(2, $"RotateSecret API_CLIENT: {clientId}");

            return Json(new { success = true, message = "Đã cấp mật khẩu mới. Mật khẩu cũ hết hiệu lực.", clientId, clientSecret = secret });
        }

        public async Task<IActionResult> Logs(int? clientId, DateTime? from, DateTime? to, int? status, int page = 1, int pageSize = 100)
        {
            var fromDate = (from ?? DateTime.Today.AddDays(-7)).Date;
            var toDate = (to ?? DateTime.Today).Date.AddDays(1);

            var query = _context.ApiRequestLogs.AsNoTracking()
                .Where(x => x.Created >= fromDate && x.Created < toDate);
            if (clientId.HasValue) query = query.Where(x => x.ApiClientId == clientId.Value);
            if (status == 2) query = query.Where(x => x.StatusCode < 400);
            if (status == 4) query = query.Where(x => x.StatusCode >= 400);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Clients = await _context.ApiClients.AsNoTracking()
                .OrderBy(x => x.Name)
                .ToDictionaryAsync(x => x.Id, x => x.Name);
            ViewBag.ClientId = clientId;
            ViewBag.From = fromDate.ToString("yyyy-MM-dd");
            ViewBag.To = toDate.AddDays(-1).ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;

            return View(items);
        }
    }
}
