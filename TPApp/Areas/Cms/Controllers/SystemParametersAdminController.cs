using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Services.PartnerSync;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class SystemParametersAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 99; // Dùng 99 cho System Params

        public SystemParametersAdminController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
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

        public async Task<IActionResult> Index(
            string? keyword, string? domain, bool? status,
            string? sortBy, string? sortDir,
            int page = 1, int pageSize = 30)
        {
            var query = _context.SystemParameters.AsNoTracking();

            // Filters
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => 
                    (x.Name != null && x.Name.ToLower().Contains(kw)) ||
                    (x.Val != null && x.Val.ToLower().Contains(kw)
                        && !(x.Name.StartsWith("PARTNER_") && x.Name.EndsWith("_SECRET"))) ||
                    (x.Description != null && x.Description.ToLower().Contains(kw)));
            }
            if (!string.IsNullOrWhiteSpace(domain))
            {
                var d = domain.Trim().ToLower();
                query = query.Where(x => x.Domain != null && x.Domain.ToLower().Contains(d));
            }
            if (status.HasValue)
            {
                query = query.Where(x => x.Activated == status.Value);
            }

            // Sort
            query = sortBy?.ToLower() switch
            {
                "name" => sortDir == "desc" ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name),
                "val" => sortDir == "desc" ? query.OrderByDescending(x => x.Val) : query.OrderBy(x => x.Val),
                "domain" => sortDir == "desc" ? query.OrderByDescending(x => x.Domain) : query.OrderBy(x => x.Domain),
                "description" => sortDir == "desc" ? query.OrderByDescending(x => x.Description) : query.OrderBy(x => x.Description),
                "activated" => sortDir == "desc" ? query.OrderByDescending(x => x.Activated) : query.OrderBy(x => x.Activated),
                _ => query.OrderByDescending(x => x.ID)
            };

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.StartIndex = (page - 1) * pageSize + 1;
            ViewBag.Keyword = keyword;
            ViewBag.DomainFilter = domain;
            ViewBag.StatusFilter = status;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = sortDir;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", items);

            return View(items);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SystemParameter model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = "Dữ liệu không hợp lệ.", errors });
            }

            try
            {
                if (model.ID == 0) // Create
                {
                    // Check if name already exists in the same domain
                    var exists = await _context.SystemParameters
                        .AnyAsync(x => x.Name == model.Name && x.Domain == model.Domain);
                    if (exists)
                        return Json(new { success = false, message = "Tên tham số đã tồn tại trong domain này." });

                    model.SiteId = GetSiteId();
                    _context.SystemParameters.Add(model);
                    await _context.SaveChangesAsync();
                    await WriteLog(1, $"Create SYS_PARAM: {model.Name}");

                    return Json(new { success = true, message = "Thêm tham số thành công!" });
                }
                else // Update
                {
                    var entity = await _context.SystemParameters.FindAsync(model.ID);
                    if (entity == null)
                        return Json(new { success = false, message = "Không tìm thấy tham số." });

                    // Check duplicate name
                    var exists = await _context.SystemParameters
                        .AnyAsync(x => x.Name == model.Name && x.Domain == model.Domain && x.ID != model.ID);
                    if (exists)
                        return Json(new { success = false, message = "Tên tham số đã tồn tại trong domain này." });

                    // Mật khẩu đối tác hiển thị dạng che: giữ nguyên nếu không nhập giá trị mới
                    var keepSecret = PartnerParameters.IsSecret(entity.Name) && model.Val == PartnerParameters.Mask;
                    if (keepSecret && model.Name != entity.Name)
                        return Json(new { success = false, message = "Đổi tên tham số mật khẩu thì phải nhập lại giá trị." });

                    entity.Name = model.Name;
                    if (!keepSecret) entity.Val = model.Val;
                    entity.Val2 = model.Val2;
                    entity.Domain = model.Domain;
                    entity.Description = model.Description;
                    entity.IsSystem = model.IsSystem;
                    // Do not update Activated here to prevent accidental override, handle in ToggleActive or keep if checkbox is present
                    entity.Activated = model.Activated; 

                    await _context.SaveChangesAsync();
                    await WriteLog(2, $"Update SYS_PARAM: {model.Name}");

                    return Json(new { success = true, message = "Cập nhật tham số thành công!" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var entity = await _context.SystemParameters.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy tham số." });

            entity.Activated = !entity.Activated;
            await _context.SaveChangesAsync();

            await WriteLog(2, $"ToggleActive SYS_PARAM: {entity.Name} -> {entity.Activated}");

            var statusStr = entity.Activated ? "Kích hoạt" : "Vô hiệu hóa";
            return Json(new { success = true, message = $"Đã {statusStr} tham số {entity.Name}." });
        }
        
        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _context.SystemParameters.FindAsync(id);
            if (entity == null) return NotFound();
            _context.Entry(entity).State = EntityState.Detached;
            entity.Val = PartnerParameters.Display(entity.Name, entity.Val);
            return Json(entity);
        }
    }
}
