using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using TPApp.Helpers;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    [TypeFilter(typeof(ClearHomeCacheFilter))]
    public class YeuCauCongNgheAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private const int YeuCauMenuId = 67; // Danh mục gốc của Yêu cầu công nghệ

        public YeuCauCongNgheAdminController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private int GetSiteId() =>
            int.TryParse(_configuration["AppSettings:SiteId"], out var id) ? id : 1;

        private async Task<List<int>> GetYeuCauMenuIdsAsync()
        {
            var menuIds = await _context.Menus
                .Where(m => m.MenuId == YeuCauMenuId || m.ParentId == YeuCauMenuId)
                .Select(m => m.MenuId)
                .ToListAsync();
            return menuIds;
        }

        private async Task PrepareViewBagsAsync(int? selectedMenuId = null, int? selectedStatusId = null)
        {
            var validMenuIds = await GetYeuCauMenuIdsAsync();
            var menus = await _context.Menus
                .Where(m => validMenuIds.Contains(m.MenuId))
                .OrderBy(m => m.Sort)
                .Select(m => new { m.MenuId, Title = m.ParentId == null ? m.Title : $"-- {m.Title}" })
                .ToListAsync();

            ViewBag.Menus = new SelectList(menus, "MenuId", "Title", selectedMenuId);

            var statuses = await _context.Statuses.OrderBy(s => s.StatusId).ToListAsync();
            ViewBag.Statuses = statuses;
            ViewBag.StatusesList = new SelectList(statuses, "StatusId", "Title", selectedStatusId);
        }

        // ── INDEX ──
        public async Task<IActionResult> Index(
            string? keyword, int? statusId,
            DateTime? createdFrom, DateTime? createdTo,
            string? sortBy, string? sortDir,
            int page = 1, int pageSize = 30)
        {
            var configSiteId = GetSiteId();
            var validMenuIds = await GetYeuCauMenuIdsAsync();

            var query = _context.ContentsYeuCaus.AsNoTracking()
                .Where(p => validMenuIds.Contains(p.MenuId ?? 0));

            // Filters
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(p =>
                    (p.Title != null && p.Title.ToLower().Contains(kw)) ||
                    (p.Description != null && p.Description.ToLower().Contains(kw)));
            }
            if (statusId.HasValue)
                query = query.Where(p => p.StatusId == statusId.Value);
            if (createdFrom.HasValue)
                query = query.Where(p => p.Created >= createdFrom.Value);
            if (createdTo.HasValue)
                query = query.Where(p => p.Created <= createdTo.Value.AddDays(1));

            // Sort
            query = sortBy?.ToLower() switch
            {
                "title" => sortDir == "desc" ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                "created" => sortDir == "desc" ? query.OrderByDescending(p => p.Created) : query.OrderBy(p => p.Created),
                "published" => sortDir == "desc" ? query.OrderByDescending(p => p.PublishedDate) : query.OrderBy(p => p.PublishedDate),
                _ => query.OrderByDescending(p => p.Created)
            };

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = Math.Clamp(page, 1, Math.Max(1, totalPages));

            await PrepareViewBagsAsync(null, statusId);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Keyword = keyword;
            ViewBag.CreatedFrom = createdFrom?.ToString("yyyy-MM-dd");
            ViewBag.CreatedTo = createdTo?.ToString("yyyy-MM-dd");
            ViewBag.SortBy = sortBy;
            ViewBag.SortDir = sortDir;
            ViewBag.CurrentSiteId = configSiteId;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", items);

            return View(items);
        }

        // ── CREATE ──
        public async Task<IActionResult> Create()
        {
            await PrepareViewBagsAsync();
            var model = new ContentsYeuCau
            {
                Created = DateTime.Now,
                PublishedDate = DateTime.Now,
                LanguageId = 1,
                SiteId = GetSiteId(),
                StatusId = 3, // Mặc định xuất bản
                Domain = "techport.vn"
            };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContentsYeuCau model)
        {
            ModelState.Remove("Domain");
            if (ModelState.IsValid)
            {
                model.Created = DateTime.Now;
                model.Creator = User.Identity?.Name;
                model.LanguageId = 1;
                model.SiteId = GetSiteId();
                if (string.IsNullOrEmpty(model.Domain)) model.Domain = "techport.vn";

                // Tự động tạo QueryString từ Title nếu chưa có
                if (string.IsNullOrWhiteSpace(model.QueryString))
                    model.QueryString = SlugHelper.Slugify(model.Title);

                _context.ContentsYeuCaus.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã thêm mới thành công.";
                return RedirectToAction(nameof(Index));
            }
            await PrepareViewBagsAsync(model.MenuId, model.StatusId);
            return View(model);
        }

        // ── EDIT ──
        public async Task<IActionResult> Edit(long id)
        {
            var entity = await _context.ContentsYeuCaus.FindAsync(id);
            if (entity == null) return NotFound();

            await PrepareViewBagsAsync(entity.MenuId, entity.StatusId);
            return View(entity);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, ContentsYeuCau model)
        {
            if (id != model.Id) return NotFound();

            ModelState.Remove("Domain");
            if (ModelState.IsValid)
            {
                var entity = await _context.ContentsYeuCaus.FindAsync(id);
                if (entity == null) return NotFound();

                entity.Title = model.Title;
                // Tự động tạo QueryString từ Title nếu chưa có
                entity.QueryString = string.IsNullOrWhiteSpace(model.QueryString)
                    ? SlugHelper.Slugify(model.Title)
                    : model.QueryString;
                entity.Description = model.Description;
                entity.Contents = model.Contents;
                entity.Image = model.Image;
                entity.MenuId = model.MenuId;
                entity.StatusId = model.StatusId;
                entity.PublishedDate = model.PublishedDate;
                entity.Modified = DateTime.Now;
                entity.Modifier = User.Identity?.Name;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật thành công.";
                return RedirectToAction(nameof(Index));
            }
            await PrepareViewBagsAsync(model.MenuId, model.StatusId);
            return View(model);
        }

        // ── DELETE ──
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var entity = await _context.ContentsYeuCaus.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy nội dung." });

            _context.ContentsYeuCaus.Remove(entity);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã xóa nội dung #" + id });
        }

        // ── TOGGLE ACTIVATE (StatusId) ──
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActivate(long id)
        {
            var entity = await _context.ContentsYeuCaus.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy nội dung." });

            // StatusId = 3 is Activated, 1 is draft/deactivated
            entity.StatusId = entity.StatusId == 3 ? 1 : 3;
            await _context.SaveChangesAsync();

            var statusStr = entity.StatusId == 3 ? "Kích hoạt" : "Hủy kích hoạt";
            return Json(new { success = true, message = $"Đã {statusStr.ToLower()} nội dung #{id}", activated = entity.StatusId == 3 });
        }

        // ── QUICK CONFIG ──
        [HttpGet]
        public async Task<IActionResult> QuickConfig(long id)
        {
            var entity = await _context.ContentsYeuCaus.FindAsync(id);
            if (entity == null)
                return NotFound("Không tìm thấy bản ghi.");

            ViewBag.Statuses = new SelectList(
                await _context.Statuses.AsNoTracking()
                    .OrderBy(s => s.StatusId)
                    .ToListAsync(),
                "StatusId", "Title", entity.StatusId);

            return PartialView("_QuickConfigPartial", entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickConfig(long id, int? statusId, bool isHot, bool isNew)
        {
            var entity = await _context.ContentsYeuCaus.FindAsync(id);
            if (entity == null)
                return Json(new { success = false, message = "Không tìm thấy bản ghi." });

            if (statusId.HasValue)
            {
                var statusExists = await _context.Statuses.AsNoTracking().AnyAsync(s => s.StatusId == statusId.Value);
                if (!statusExists) return Json(new { success = false, message = "Trạng thái không hợp lệ." });
            }

            if (statusId == 3)
            {
                if (string.IsNullOrWhiteSpace(entity.Title)) return Json(new { success = false, message = "Không thể xuất bản: bài viết chưa có tiêu đề." });
                if (!entity.MenuId.HasValue) return Json(new { success = false, message = "Không thể xuất bản: bài viết chưa có danh mục." });
            }

            entity.StatusId = statusId;
            entity.IsHot = isHot;
            entity.IsNew = isNew;
            entity.Modified = DateTime.Now;
            entity.Modifier = User.Identity?.Name;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã cập nhật cấu hình." });
        }
    }
}
