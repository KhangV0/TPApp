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
    public class CmsRoleAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 102; // Log ID for Roles Admin

        public CmsRoleAdminController(AppDbContext context, IConfiguration configuration)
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
        public async Task<IActionResult> Index(string? keyword, int? parentId, int page = 1, int pageSize = 30)
        {
            var siteId = GetSiteId();

            var query = _context.CmsRoles.AsNoTracking()
                .Where(r => r.LanguageId == 1 && (r.SiteId == null || r.SiteId == siteId));

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(r => r.Title != null && r.Title.ToLower().Contains(kw));
            }

            if (parentId.HasValue)
            {
                query = query.Where(r => r.ParentId == parentId.Value);
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            var items = await query
                .OrderBy(r => r.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.ParentId = parentId;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.StartIndex = (page - 1) * pageSize + 1;

            var allRoles = await _context.CmsRoles.AsNoTracking()
                .Where(r => r.LanguageId == 1 && (r.SiteId == null || r.SiteId == siteId))
                .OrderBy(r => r.Title)
                .ToListAsync();

            ViewBag.ParentRoles = BuildRoleTree(allRoles, null, 0);

            // Fetch parent titles for display
            var parentIds = items.Where(i => i.ParentId.HasValue && i.ParentId > 0).Select(i => i.ParentId.Value).Distinct().ToList();
            var parentDict = await _context.CmsRoles.AsNoTracking()
                .Where(r => parentIds.Contains(r.RoleId))
                .ToDictionaryAsync(r => r.RoleId, r => r.Title);

            var listItems = items.Select(i => new CmsRoleListItem
            {
                RoleId = i.RoleId,
                Title = i.Title,
                Description = i.Description,
                ParentId = i.ParentId,
                ParentTitle = (i.ParentId.HasValue && parentDict.ContainsKey(i.ParentId.Value)) ? parentDict[i.ParentId.Value] : null
            }).ToList();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", listItems);

            return View(listItems);
        }

        // ─────────────────────────────────────────
        // CREATE
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new CmsRoleFormVm
            {
                LanguageId = 1,
                Domain = _configuration["AppSettings:MainDomain"]?.TrimEnd('/') ?? "",
                SiteId = GetSiteId()
            };
            await LoadFormSelectListsAsync();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CmsRoleFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            var entity = new CmsRole
            {
                Title = vm.Title,
                Description = vm.Description,
                ParentId = vm.ParentId,
                LanguageId = vm.LanguageId,
                Domain = vm.Domain ?? "",
                SiteId = vm.SiteId
            };

            _context.CmsRoles.Add(entity);
            await _context.SaveChangesAsync();
            await WriteLog(1, $"Create Role: {entity.Title}");

            TempData["Success"] = "Thêm vai trò (Role) thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // EDIT
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.CmsRoles.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new CmsRoleFormVm
            {
                RoleId = entity.RoleId,
                Title = entity.Title,
                Description = entity.Description,
                ParentId = entity.ParentId,
                LanguageId = entity.LanguageId ?? 1,
                Domain = entity.Domain,
                SiteId = entity.SiteId
            };

            await LoadFormSelectListsAsync(id);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CmsRoleFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync(vm.RoleId);
                return View(vm);
            }

            var entity = await _context.CmsRoles.FindAsync(vm.RoleId);
            if (entity == null) return NotFound();

            entity.Title = vm.Title;
            entity.Description = vm.Description;
            entity.ParentId = vm.ParentId;

            await _context.SaveChangesAsync();
            await WriteLog(2, $"Update Role: {entity.Title}");

            TempData["Success"] = "Cập nhật vai trò thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.CmsRoles.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy vai trò (Role)." });

            // Check if role is used in permissions
            var hasPermissions = await _context.SysFuncRolesStatusPermissions.AnyAsync(p => p.RoleId == id);
            if (hasPermissions)
            {
                return Json(new { success = false, message = "Không thể xóa Role này vì đang được phân quyền tính năng." });
            }
            
            // Check if role is assigned to users
            var hasUsers = await _context.CmsUserRoles.AnyAsync(u => u.RoleId == id);
            if (hasUsers)
            {
                return Json(new { success = false, message = "Không thể xóa Role này vì đang được gán cho người dùng." });
            }

            // Check if role has children
            var hasChildren = await _context.CmsRoles.AnyAsync(r => r.ParentId == id);
            if (hasChildren)
            {
                return Json(new { success = false, message = "Không thể xóa Role này vì nó có chứa các Role con." });
            }

            _context.CmsRoles.Remove(entity);
            await _context.SaveChangesAsync();
            await WriteLog(3, $"Delete Role: {entity.Title}");

            return Json(new { success = true, message = $"Đã xóa Role {entity.Title}." });
        }

        // ─────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────
        private async Task LoadFormSelectListsAsync(int? excludeId = null)
        {
            var siteId = GetSiteId();
            var roles = await _context.CmsRoles.AsNoTracking()
                .Where(r => r.LanguageId == 1 && (r.SiteId == null || r.SiteId == siteId))
                .OrderBy(r => r.Title)
                .ToListAsync();

            var roleItems = BuildRoleTree(roles, null, 0, excludeId);
            ViewBag.ParentRoles = new SelectList(roleItems, "Value", "Text");
        }

        private List<SelectListItem> BuildRoleTree(List<CmsRole> allRoles, int? parentId, int level, int? excludeId = null)
        {
            var result = new List<SelectListItem>();
            var children = allRoles.Where(r =>
                parentId == null
                    ? (r.ParentId == null || r.ParentId == 0)
                    : r.ParentId == parentId
            ).ToList();

            foreach (var child in children)
            {
                if (excludeId.HasValue && child.RoleId == excludeId.Value) continue;

                var prefix = level > 0 ? new string(' ', (level - 1) * 4) + "|__" : "";
                result.Add(new SelectListItem
                {
                    Value = child.RoleId.ToString(),
                    Text = prefix + child.Title
                });
                result.AddRange(BuildRoleTree(allRoles, child.RoleId, level + 1, excludeId));
            }
            return result;
        }
    }

    // ─────────────────────────────────────────
    // DTOs
    // ─────────────────────────────────────────
    public class CmsRoleListItem
    {
        public int RoleId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        public string? ParentTitle { get; set; }
    }

    public class CmsRoleFormVm
    {
        public int RoleId { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Tên vai trò không được để trống.")]
        public string? Title { get; set; }

        public string? Description { get; set; }
        public int? ParentId { get; set; }

        public string? Domain { get; set; }
        public int LanguageId { get; set; } = 1;
        public int? SiteId { get; set; }
    }
}
