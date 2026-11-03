using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;

namespace TPApp.Areas.Cms.Controllers
{
    [Area("Cms")]
    [Authorize(Policy = "CmsAccess")]
    public class SearchIndexController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SearchIndexController> _logger;

        public SearchIndexController(AppDbContext context, ILogger<SearchIndexController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // POST: /cms/SearchIndex/Reindex
        // Gọi stored proc dbo.uspReIndexSearchContents để dựng lại chỉ mục tìm kiếm.
        // Store không nhận tham số (site chỉ có 1 ngôn ngữ).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reindex()
        {
            try
            {
                // Reindex quét toàn bộ SanPhamCNTB/NhaCungUng/NhaTuVan/Contents → nới command timeout.
                _context.Database.SetCommandTimeout(600);
                await _context.Database.ExecuteSqlRawAsync("EXEC dbo.uspReIndexSearchContents");

                var total = await _context.SearchIndexContents.CountAsync();

                _logger.LogInformation("Reindex search contents thành công bởi {User}: {Total} bản ghi",
                    User.Identity?.Name, total);

                return Json(new { success = true, message = $"Đã cập nhật chỉ mục tìm kiếm ({total:N0} bản ghi)." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi reindex search contents");
                return Json(new { success = false, message = "Lỗi cập nhật chỉ mục: " + ex.Message });
            }
        }
    }
}
