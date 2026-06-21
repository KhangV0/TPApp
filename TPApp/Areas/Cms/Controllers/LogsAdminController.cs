using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class LogsAdminController : Controller
    {
        private readonly AppDbContext _context;

        public LogsAdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? keyword, string? userName, 
            DateTime? fromDate, DateTime? toDate,
            int page = 1, int pageSize = 50)
        {
            var query = _context.Logs.AsNoTracking();

            // Filters
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                query = query.Where(x => 
                    (x.Content != null && x.Content.ToLower().Contains(kw)) ||
                    (x.ClientIP != null && x.ClientIP.ToLower().Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(userName))
            {
                var un = userName.Trim().ToLower();
                query = query.Where(x => x.UserName != null && x.UserName.ToLower().Contains(un));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(x => x.ActTime >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                var endDay = toDate.Value.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.ActTime <= endDay);
            }

            // Mặc định sắp xếp giảm dần theo ActTime
            query = query.OrderByDescending(x => x.ActTime).ThenByDescending(x => x.LogID);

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
            ViewBag.Keyword = keyword;
            ViewBag.UserNameFilter = userName;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            ViewBag.StartIndex = (page - 1) * pageSize + 1;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListPartial", items);

            return View(items);
        }
    }
}
