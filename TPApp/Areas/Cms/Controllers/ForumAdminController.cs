using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using System.Linq;

namespace TPApp.Areas.Cms.Controllers
{
    public class ForumAdminListItemVm
    {
        public int ForumYCTBId { get; set; }
        public string Title { get; set; }
        public string NoiDung { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int? StatusId { get; set; }
        public DateTime? Created { get; set; }
        public int CommentCount { get; set; }
    }

    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class ForumAdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly TPApp.Interfaces.ICntbMasterService _masterService;

        public ForumAdminController(AppDbContext context, TPApp.Interfaces.ICntbMasterService masterService)
        {
            _context = context;
            _masterService = masterService;
        }

        // ================= DANH SÁCH THẢO LUẬN (YCTB) =================
        public IActionResult Index(
            string? keyword, int? statusId, DateTime? createdFrom, DateTime? createdTo,
            int page = 1, int pageSize = 30)
        {
            var query = _context.ForumYCTBs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => 
                    (x.Title != null && x.Title.Contains(keyword)) ||
                    (x.NoiDung != null && x.NoiDung.Contains(keyword)) ||
                    (x.FullName != null && x.FullName.Contains(keyword))
                );
            }

            if (statusId.HasValue)
            {
                query = query.Where(x => x.StatusId == statusId.Value);
            }

            if (createdFrom.HasValue)
            {
                query = query.Where(x => x.Created >= createdFrom.Value);
            }

            if (createdTo.HasValue)
            {
                query = query.Where(x => x.Created <= createdTo.Value.AddDays(1));
            }

            query = query.OrderByDescending(x => x.Created);
            
            int totalCount = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(x => new ForumAdminListItemVm
                {
                    ForumYCTBId = x.ForumYCTBId,
                    Title = x.Title,
                    NoiDung = x.NoiDung,
                    FullName = x.FullName,
                    Email = x.Email,
                    Phone = x.Phone,
                    StatusId = x.StatusId,
                    Created = x.Created,
                    CommentCount = _context.CommentsYCTBs.Count(c => c.TargetId == x.ForumYCTBId && c.CommentTypeId == 2)
                }).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.TotalCount = totalCount;
            ViewBag.Keyword = keyword;
            ViewBag.StatusId = statusId;
            ViewBag.CreatedFrom = createdFrom?.ToString("yyyy-MM-dd");
            ViewBag.CreatedTo = createdTo?.ToString("yyyy-MM-dd");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ListPartial", items);
            }
            
            return View(items);
        }

        // ================= CHI TIẾT & SỬA THẢO LUẬN =================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.ForumYCTBs.FirstOrDefaultAsync(x => x.ForumYCTBId == id);
            if (item == null) return NotFound();

            // Fetch comments
            ViewBag.Comments = await _context.CommentsYCTBs
                .Where(c => c.TargetId == id && c.CommentTypeId == 2)
                .OrderByDescending(c => c.Created)
                .ToListAsync();

            ViewBag.LinhVucList = await _masterService.GetLinhVucAsync();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ForumYCTB model, string[] categoryIds)
        {
            var item = await _context.ForumYCTBs.FirstOrDefaultAsync(x => x.ForumYCTBId == model.ForumYCTBId);
            if (item == null) return NotFound();

            item.Title = model.Title;
            item.NoiDung = model.NoiDung;
            item.FullName = model.FullName;
            item.StatusId = model.StatusId;
            
            if (categoryIds != null && categoryIds.Any())
            {
                item.CategoryId = ";" + string.Join(";", categoryIds) + ";";
            }
            else
            {
                item.CategoryId = null;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật thảo luận thành công.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult IndexTuVan(int page = 1, int pageSize = 30)
        {
            var query = _context.ForumYCDVs.OrderByDescending(x => x.Created);
            
            int totalCount = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.CurrentPage = page;
            
            return View(items);
        }

        [HttpPost]
        public IActionResult UpdateTopicStatus(int id, int type, int statusId)
        {
            // type 1 = YCTB, 2 = YCDV
            if (type == 1)
            {
                var topic = _context.ForumYCTBs.FirstOrDefault(x => x.ForumYCTBId == id);
                if (topic != null)
                {
                    topic.StatusId = statusId;
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var topic = _context.ForumYCDVs.FirstOrDefault(x => x.ForumYCDVId == id);
                if (topic != null)
                {
                    topic.StatusId = statusId;
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(IndexTuVan));
            }
        }

        // ================= DANH SÁCH TRẢ LỜI =================
        public IActionResult Comments(
            string? keyword, int? statusId, int? targetId, DateTime? createdFrom,
            int page = 1, int pageSize = 30)
        {
            var query = _context.CommentsYCTBs.AsQueryable()
                .Where(c => c.CommentTypeId == 2);
            
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(c => 
                    (c.Contents != null && c.Contents.Contains(keyword)) ||
                    (c.Name != null && c.Name.Contains(keyword)) ||
                    (c.Email != null && c.Email.Contains(keyword)));
            }

            if (statusId.HasValue)
            {
                query = query.Where(c => c.StatusId == statusId.Value);
            }

            if (targetId.HasValue)
            {
                query = query.Where(c => c.TargetId == targetId.Value);
            }

            if (createdFrom.HasValue)
            {
                query = query.Where(c => c.Created >= createdFrom.Value);
            }

            query = query.OrderByDescending(x => x.Created);

            int totalCount = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.TotalCount = totalCount;
            ViewBag.Keyword = keyword;
            ViewBag.StatusId = statusId;
            ViewBag.TargetId = targetId;
            ViewBag.CreatedFrom = createdFrom?.ToString("yyyy-MM-dd");

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_CommentsListPartial", items);
            }
            
            return View(items);
        }

        [HttpPost]
        public IActionResult UpdateCommentStatus(long id, byte statusId)
        {
            var comment = _context.CommentsYCTBs.FirstOrDefault(x => x.CommentYCTBId == id);
            if (comment != null)
            {
                comment.StatusId = statusId;
                _context.SaveChanges();
            }
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }
            return RedirectToAction(nameof(Comments));
        }

        [HttpPost]
        public IActionResult DeleteComment(long id)
        {
            var comment = _context.CommentsYCTBs.FirstOrDefault(x => x.CommentYCTBId == id);
            if (comment != null)
            {
                _context.CommentsYCTBs.Remove(comment);
                _context.SaveChanges();
                return Json(new { success = true, message = "Xóa bình luận thành công." });
            }
            return Json(new { success = false, message = "Không tìm thấy bình luận." });
        }
    }
}
