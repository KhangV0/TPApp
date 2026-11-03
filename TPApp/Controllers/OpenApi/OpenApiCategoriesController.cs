using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Controllers.OpenApi
{
    /// <summary>Danh mục / lĩnh vực dùng chung để ánh xạ mã (categories, linhVuc, dichVu).</summary>
    [Route("api/v1/categories")]
    [Authorize(Policy = OpenApiConstants.Policies.AnyClient)]
    public class OpenApiCategoriesController : OpenApiControllerBase
    {
        private readonly AppDbContext _context;

        public OpenApiCategoriesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Toàn bộ danh mục (cây phân cấp qua parentId).</summary>
        /// <param name="parentId">Chỉ lấy danh mục con trực tiếp của mã này.</param>
        [HttpGet]
        [ResponseCache(Duration = 600, Location = ResponseCacheLocation.Client)]
        [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(int? parentId)
        {
            var query = _context.Categories.AsNoTracking().Where(x => x.LanguageId == LangId);
            if (parentId.HasValue) query = query.Where(x => x.ParentId == parentId.Value);

            return await query
                .OrderBy(x => x.ParentId).ThenBy(x => x.Sort).ThenBy(x => x.CatId)
                .Select(x => new CategoryDto(x.CatId, x.Title, x.ParentId))
                .ToListAsync();
        }
    }
}
