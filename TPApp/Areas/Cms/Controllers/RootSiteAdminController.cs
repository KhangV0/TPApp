using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class RootSiteAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int LogFunctionId = 103; // Log ID for RootSite Admin

        public RootSiteAdminController(AppDbContext context, IConfiguration configuration)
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
        public async Task<IActionResult> Index(string? keyword, int page = 1, int pageSize = 30)
        {
            var query = _context.RootSites.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(r => (r.SiteName != null && r.SiteName.ToLower().Contains(kw)) ||
                                         (r.DomainURL != null && r.DomainURL.ToLower().Contains(kw)));
            }

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            var items = await query
                .OrderBy(r => r.SiteId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.StartIndex = (page - 1) * pageSize + 1;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", items);

            return View(items);
        }

        // ─────────────────────────────────────────
        // CREATE
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new RootSiteFormVm
            {
                LanguageId = 1,
                Domain = _configuration["AppSettings:MainDomain"]?.TrimEnd('/') ?? "",
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RootSiteFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var entity = new RootSite
            {
                SiteId = vm.SiteId,
                SiteName = vm.SiteName,
                DomainURL = vm.DomainURL,
                Template = vm.Template,
                SourcePath = vm.SourcePath,
                NguoiLienHeId = vm.NguoiLienHeId,
                ThongTinLienHe = vm.ThongTinLienHe,
                LanguageId = vm.LanguageId,
                Domain = vm.Domain ?? "",
                ParentId = vm.ParentId,
                
                Created = DateTime.Now,
                Creator = User.Identity?.Name,
                Modified = DateTime.Now,
                Modifier = User.Identity?.Name
            };

            _context.RootSites.Add(entity);
            await _context.SaveChangesAsync();
            await WriteLog(1, $"Create RootSite: {entity.SiteName}");

            TempData["Success"] = "Thêm Site thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // EDIT
        // ─────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.RootSites.FindAsync(id);
            if (entity == null) return NotFound();

            var vm = new RootSiteFormVm
            {
                Id = entity.Id,
                SiteId = entity.SiteId,
                SiteName = entity.SiteName,
                DomainURL = entity.DomainURL,
                Template = entity.Template,
                SourcePath = entity.SourcePath,
                NguoiLienHeId = entity.NguoiLienHeId,
                ThongTinLienHe = entity.ThongTinLienHe,
                LanguageId = entity.LanguageId ?? 1,
                Domain = entity.Domain,
                ParentId = entity.ParentId
            };

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RootSiteFormVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var entity = await _context.RootSites.FindAsync(vm.Id);
            if (entity == null) return NotFound();

            entity.SiteId = vm.SiteId;
            entity.SiteName = vm.SiteName;
            entity.DomainURL = vm.DomainURL;
            entity.Template = vm.Template;
            entity.SourcePath = vm.SourcePath;
            entity.NguoiLienHeId = vm.NguoiLienHeId;
            entity.ThongTinLienHe = vm.ThongTinLienHe;
            entity.ParentId = vm.ParentId;
            
            entity.Modified = DateTime.Now;
            entity.Modifier = User.Identity?.Name;

            await _context.SaveChangesAsync();
            await WriteLog(2, $"Update RootSite: {entity.SiteName}");

            TempData["Success"] = "Cập nhật Site thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────
        // DELETE
        // ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.RootSites.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy Site." });

            _context.RootSites.Remove(entity);
            await _context.SaveChangesAsync();
            await WriteLog(3, $"Delete RootSite: {entity.SiteName}");

            return Json(new { success = true, message = $"Đã xóa Site {entity.SiteName}." });
        }
    }

    // ─────────────────────────────────────────
    // DTOs
    // ─────────────────────────────────────────
    public class RootSiteFormVm
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Mã Site không được để trống.")]
        public int SiteId { get; set; }

        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Tên Site không được để trống.")]
        public string? SiteName { get; set; }

        public string? DomainURL { get; set; }
        public string? Template { get; set; }
        public string? SourcePath { get; set; }
        public int? NguoiLienHeId { get; set; }
        public string? ThongTinLienHe { get; set; }

        public string? Domain { get; set; }
        public int LanguageId { get; set; } = 1;
        public int? ParentId { get; set; }
    }
}
