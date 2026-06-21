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
    public class SysFunctionAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 100; // Choose a Log function ID for SysFunction

        public SysFunctionAdminController(AppDbContext context, IConfiguration configuration)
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
            string? keyword, bool? isStatus, int? parentId,
            string? sortBy, string? sortDir,
            int page = 1, int pageSize = 30)
        {
            var siteId = GetSiteId();

            var query = _context.SysFunctions.AsNoTracking()
                .Where(f => f.LanguageId == 1 && (f.SiteId == null || f.SiteId == siteId));

            // Filters
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(f => f.FunctionName != null && f.FunctionName.ToLower().Contains(kw));
            }
            if (isStatus.HasValue)
                query = query.Where(f => f.IsStatus == isStatus.Value);
                
            if (parentId.HasValue)
                query = query.Where(f => f.ParentId == parentId.Value);
            else
                query = query.Where(f => f.ParentId == null || f.ParentId == 0);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            // Sorting
            bool asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
            query = (sortBy?.ToLower()) switch
            {
                "functionname" => asc ? query.OrderBy(f => f.FunctionName) : query.OrderByDescending(f => f.FunctionName),
                "sort" => asc ? query.OrderBy(f => f.Sort) : query.OrderByDescending(f => f.Sort),
                "url" => asc ? query.OrderBy(f => f.URL) : query.OrderByDescending(f => f.URL),
                _ => query.OrderBy(f => f.Sort).ThenBy(f => f.FunctionName)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(f => new SysFunctionListItem
                {
                    FunctionId = f.FunctionId,
                    FunctionName = f.FunctionName ?? "",
                    URL = f.URL,
                    ParentId = f.ParentId,
                    ParentTitle = f.ParentId.HasValue && f.ParentId.Value > 0
                        ? _context.SysFunctions.Where(p => p.FunctionId == f.ParentId.Value)
                            .Select(p => p.FunctionName).FirstOrDefault()
                        : null,
                    Sort = f.Sort,
                    IsStatus = f.IsStatus,
                    IsMenu = f.IsMenu,
                    IsShow = f.IsShow
                })
                .ToListAsync();

            // ViewBag
            ViewBag.Keyword = keyword;
            ViewBag.IsStatus = isStatus;
            ViewBag.ParentId = parentId;
            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = sortDir;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.StartIndex = (page - 1) * pageSize + 1;

            // Parent menu tree for filter
            var allFunctions = await _context.SysFunctions.AsNoTracking()
                .Where(f => f.LanguageId == 1 && (f.SiteId == null || f.SiteId == siteId))
                .OrderBy(f => f.Sort)
                .ToListAsync();
            ViewBag.ParentFunctions = BuildFunctionTree(allFunctions, null, 0);

            // Breadcrumb info for drill-down
            if (parentId.HasValue && parentId.Value > 0)
            {
                var browseParent = await _context.SysFunctions.AsNoTracking()
                    .Where(f => f.FunctionId == parentId.Value)
                    .Select(f => new { f.FunctionId, f.FunctionName, f.ParentId })
                    .FirstOrDefaultAsync();
                ViewBag.BrowseParentTitle = browseParent?.FunctionName;
                ViewBag.BrowseParentParentId = browseParent?.ParentId;
            }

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
            var vm = new SysFunctionFormVm
            {
                IsStatus = true,
                IsMenu = true,
                IsShow = true,
                LanguageId = 1,
                Domain = _configuration["AppSettings:MainDomain"]?.TrimEnd('/') ?? "",
                SiteId = GetSiteId(),
                Sort = 0
            };
            await LoadFormSelectListsAsync();
            return View(vm);
        }

        // ─────────────────────────────────────────
        // CREATE (POST)
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SysFunctionFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            var entity = MapToEntity(vm);
            _context.SysFunctions.Add(entity);
            await _context.SaveChangesAsync();
            await WriteLog(1, $"Create SysFunction: {entity.FunctionName}");

            TempData["Success"] = "Thêm tính năng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // EDIT (GET)
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.SysFunctions.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = MapToVm(entity);
            await LoadFormSelectListsAsync();
            return View(vm);
        }

        // ─────────────────────────────────────────
        // EDIT (POST)
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SysFunctionFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadFormSelectListsAsync();
                return View(vm);
            }

            var entity = await _context.SysFunctions.FindAsync(vm.FunctionId);
            if (entity == null) return NotFound();

            entity.FunctionName = vm.FunctionName;
            entity.URL = vm.URL;
            entity.IsMenu = vm.IsMenu;
            entity.IsStatus = vm.IsStatus;
            entity.IsShow = vm.IsShow;
            entity.Domain = vm.Domain;
            entity.HrefName = vm.HrefName;
            entity.ParentId = vm.ParentId;
            entity.Sort = vm.Sort;

            await _context.SaveChangesAsync();
            await WriteLog(2, $"Update SysFunction: {entity.FunctionName}");

            TempData["Success"] = "Cập nhật tính năng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // TOGGLE STATUS
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var entity = await _context.SysFunctions.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy tính năng." });

            entity.IsStatus = !(entity.IsStatus ?? false);
            await _context.SaveChangesAsync();
            await WriteLog(2, $"ToggleStatus SysFunction: {entity.FunctionName} -> {entity.IsStatus}");

            var statusStr = entity.IsStatus == true ? "Kích hoạt" : "Vô hiệu hóa";
            return Json(new { success = true, message = $"Đã {statusStr} tính năng {entity.FunctionName}." });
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
                .ToListAsync();

            var functionItems = BuildFunctionTree(functions, null, 0);
            ViewBag.ParentFunctions = new SelectList(functionItems, "Value", "Text");
        }

        private List<SelectListItem> BuildFunctionTree(List<SysFunction> allFunctions, int? parentId, int level)
        {
            var result = new List<SelectListItem>();
            var children = allFunctions.Where(f =>
                parentId == null
                    ? (f.ParentId == null || f.ParentId == 0)
                    : f.ParentId == parentId
            ).ToList();
            foreach (var child in children)
            {
                var prefix = level > 0 ? new string(' ', (level - 1) * 4) + "|__" : "";
                result.Add(new SelectListItem
                {
                    Value = child.FunctionId.ToString(),
                    Text = prefix + child.FunctionName
                });
                result.AddRange(BuildFunctionTree(allFunctions, child.FunctionId, level + 1));
            }
            return result;
        }

        private static SysFunction MapToEntity(SysFunctionFormVm vm) => new()
        {
            FunctionName = vm.FunctionName,
            URL = vm.URL,
            IsMenu = vm.IsMenu,
            IsStatus = vm.IsStatus,
            IsShow = vm.IsShow,
            Domain = vm.Domain ?? "",
            HrefName = vm.HrefName,
            ParentId = vm.ParentId,
            Sort = vm.Sort,
            LanguageId = vm.LanguageId,
            SiteId = vm.SiteId
        };

        private static SysFunctionFormVm MapToVm(SysFunction f) => new()
        {
            FunctionId = f.FunctionId,
            FunctionName = f.FunctionName,
            URL = f.URL,
            IsMenu = f.IsMenu ?? true,
            IsStatus = f.IsStatus ?? true,
            IsShow = f.IsShow ?? true,
            Domain = f.Domain,
            HrefName = f.HrefName,
            ParentId = f.ParentId,
            Sort = f.Sort,
            LanguageId = f.LanguageId ?? 1,
            SiteId = f.SiteId
        };
    }

    // ─────────────────────────────────────────
    // DTOs
    // ─────────────────────────────────────────
    public class SysFunctionListItem
    {
        public int FunctionId { get; set; }
        public string FunctionName { get; set; } = "";
        public string? URL { get; set; }
        public int? ParentId { get; set; }
        public string? ParentTitle { get; set; }
        public int? Sort { get; set; }
        public bool? IsStatus { get; set; }
        public bool? IsMenu { get; set; }
        public bool? IsShow { get; set; }
    }

    public class SysFunctionFormVm
    {
        public int FunctionId { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Tên tính năng không được để trống.")]
        [System.ComponentModel.DataAnnotations.StringLength(255)]
        public string? FunctionName { get; set; }

        public string? URL { get; set; }
        public bool IsMenu { get; set; } = true;
        public bool IsStatus { get; set; } = true;
        public bool IsShow { get; set; } = true;
        public string? Domain { get; set; }
        public string? HrefName { get; set; }
        public int? ParentId { get; set; }
        public int? Sort { get; set; }
        public int LanguageId { get; set; } = 1;
        public int? SiteId { get; set; }
    }
}
