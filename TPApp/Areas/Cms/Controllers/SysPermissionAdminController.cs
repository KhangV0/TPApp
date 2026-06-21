using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class SysPermissionAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 101; // Log ID for Permissions

        public SysPermissionAdminController(AppDbContext context, IConfiguration configuration)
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

        // ─────────────────────────────────────────
        // LIST
        // ─────────────────────────────────────────
        public async Task<IActionResult> Index(
            int? functionId, int? roleId, int? statusId,
            int page = 1, int pageSize = 30)
        {
            var siteId = GetSiteId();

            var query = from p in _context.SysFuncRolesStatusPermissions.AsNoTracking()
                        join f in _context.SysFunctions on p.FunctionId equals f.FunctionId into fg
                        from f in fg.DefaultIfEmpty()
                        join r in _context.CmsRoles on p.RoleId equals r.RoleId into rg
                        from r in rg.DefaultIfEmpty()
                        join s in _context.Statuses on (int)p.StatusId equals s.StatusId into sg
                        from s in sg.DefaultIfEmpty()
                        where p.LanguageId == 1 && (p.SiteId == null || p.SiteId == siteId)
                        select new SysPermissionListItem
                        {
                            FunctionId = p.FunctionId,
                            RoleId = p.RoleId,
                            StatusId = p.StatusId,
                            AuditNumber = p.AuditNumber,
                            FunctionName = f != null ? f.FunctionName : "N/A",
                            RoleName = r != null ? r.Title : "N/A",
                            StatusName = s != null ? s.Title : "N/A"
                        };

            // Filters
            if (functionId.HasValue)
                query = query.Where(q => q.FunctionId == functionId.Value);
            if (roleId.HasValue)
                query = query.Where(q => q.RoleId == roleId.Value);
            if (statusId.HasValue)
                query = query.Where(q => q.StatusId == statusId.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            // Default sorting
            query = query.OrderBy(q => q.RoleName).ThenBy(q => q.FunctionName);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ViewBag
            ViewBag.FunctionId = functionId;
            ViewBag.RoleId = roleId;
            ViewBag.StatusId = statusId;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.StartIndex = (page - 1) * pageSize + 1;

            await LoadFormSelectListsAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", items);

            return View(items);
        }

        // ─────────────────────────────────────────
        // CREATE (GET)
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new SysPermissionFormVm
            {
                LanguageId = 1,
                Domain = _configuration["AppSettings:MainDomain"]?.TrimEnd('/') ?? "",
                SiteId = GetSiteId()
            };
            await LoadFormSelectListsAsync();
            return View(vm);
        }

        // ─────────────────────────────────────────
        // CREATE (POST)
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SysPermissionFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            // Check if exists
            var exists = await _context.SysFuncRolesStatusPermissions.AnyAsync(p =>
                p.FunctionId == vm.FunctionId && p.RoleId == vm.RoleId && p.StatusId == vm.StatusId);
            
            if (exists)
            {
                ModelState.AddModelError("", "Quyền này đã tồn tại trong hệ thống.");
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            var entity = new SysFuncRolesStatusPermission
            {
                FunctionId = vm.FunctionId,
                RoleId = vm.RoleId,
                StatusId = vm.StatusId,
                AuditNumber = vm.AuditNumber,
                Domain = vm.Domain ?? "",
                LanguageId = vm.LanguageId,
                SiteId = vm.SiteId,
                ParentId = 0
            };
            
            _context.SysFuncRolesStatusPermissions.Add(entity);
            await _context.SaveChangesAsync();
            await WriteLog(1, $"Create Permission: F={vm.FunctionId}, R={vm.RoleId}, S={vm.StatusId}");

            TempData["Success"] = "Thêm quyền thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // EDIT (GET)
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int functionId, int roleId, byte statusId)
        {
            var entity = await _context.SysFuncRolesStatusPermissions
                .FirstOrDefaultAsync(p => p.FunctionId == functionId && p.RoleId == roleId && p.StatusId == statusId);
            
            if (entity == null) return NotFound();

            var vm = new SysPermissionFormVm
            {
                FunctionId = entity.FunctionId,
                RoleId = entity.RoleId,
                StatusId = entity.StatusId,
                AuditNumber = entity.AuditNumber,
                Domain = entity.Domain,
                LanguageId = entity.LanguageId ?? 1,
                SiteId = entity.SiteId
            };
            await LoadFormSelectListsAsync();
            
            // Cannot edit composite keys directly, we pass them down and disable dropdowns
            return View(vm);
        }

        // ─────────────────────────────────────────
        // EDIT (POST)
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SysPermissionFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            var entity = await _context.SysFuncRolesStatusPermissions
                .FirstOrDefaultAsync(p => p.FunctionId == vm.FunctionId && p.RoleId == vm.RoleId && p.StatusId == vm.StatusId);
            
            if (entity == null) return NotFound();

            entity.AuditNumber = vm.AuditNumber;
            // Key fields (FunctionId, RoleId, StatusId) shouldn't be changed. If needed, user should delete and recreate.

            await _context.SaveChangesAsync();
            await WriteLog(2, $"Update Permission: F={vm.FunctionId}, R={vm.RoleId}, S={vm.StatusId}");

            TempData["Success"] = "Cập nhật quyền thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int functionId, int roleId, byte statusId)
        {
            var entity = await _context.SysFuncRolesStatusPermissions
                .FirstOrDefaultAsync(p => p.FunctionId == functionId && p.RoleId == roleId && p.StatusId == statusId);
                
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy quyền." });

            _context.SysFuncRolesStatusPermissions.Remove(entity);
            await _context.SaveChangesAsync();
            await WriteLog(3, $"Delete Permission: F={functionId}, R={roleId}, S={statusId}");

            return Json(new { success = true, message = "Đã xóa (thu hồi) quyền thành công." });
        }

        // ─────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────
        private async Task LoadFormSelectListsAsync()
        {
            var siteId = GetSiteId();
            
            var functions = await _context.SysFunctions.AsNoTracking()
                .Where(f => f.LanguageId == 1 && (f.SiteId == null || f.SiteId == siteId))
                .OrderBy(f => f.Sort)
                .Select(f => new { f.FunctionId, f.FunctionName })
                .ToListAsync();
            ViewBag.Functions = new SelectList(functions, "FunctionId", "FunctionName");

            var roles = await _context.CmsRoles.AsNoTracking()
                .OrderBy(r => r.Title)
                .Select(r => new { r.RoleId, r.Title })
                .ToListAsync();
            ViewBag.Roles = new SelectList(roles, "RoleId", "Title");

            var statuses = await _context.Statuses.AsNoTracking()
                .OrderBy(s => s.StatusId)
                .Select(s => new { s.StatusId, s.Title })
                .ToListAsync();
            ViewBag.Statuses = new SelectList(statuses, "StatusId", "Title");
        }
    }

    // ─────────────────────────────────────────
    // DTOs
    // ─────────────────────────────────────────
    public class SysPermissionListItem
    {
        public int FunctionId { get; set; }
        public int RoleId { get; set; }
        public byte StatusId { get; set; }
        public int? AuditNumber { get; set; }
        public string? FunctionName { get; set; }
        public string? RoleName { get; set; }
        public string? StatusName { get; set; }
    }

    public class SysPermissionFormVm
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn Tính năng.")]
        public int FunctionId { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn Nhóm quyền.")]
        public int RoleId { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn Trạng thái.")]
        public byte StatusId { get; set; }

        public int? AuditNumber { get; set; }
        public string? Domain { get; set; }
        public int LanguageId { get; set; } = 1;
        public int? SiteId { get; set; }
    }
}
