using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Interfaces;

namespace TPApp.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SanPhamCNTB>> GetNewProductsAsync(int take)
        {
            // NOTE: bEffectiveDate/eEffectiveDate range filter removed — it caused a full table scan
            // (no index on those columns). StatusId + LanguageId filter is sufficient for homepage.
            return await _context.SanPhamCNTBs
                .AsNoTracking()
                .Where(x => x.StatusId == 3 && x.LanguageId == 1)
                .OrderByDescending(x => x.Modified)
                .ThenByDescending(x => x.Created)
                .Take(take)
                .ToListAsync();
        }

        public async Task<List<SanPhamCNTB>> GetProductsByCategoryAsync(int catId, int languageId, int take)
        {
            // EXISTS on SanPhamCNTBCategory (no join + Distinct: EF drops ORDER BY after Distinct)
            return await InCategory(catId)
                .Where(p => p.LanguageId == languageId && p.StatusId == 3)
                .OrderByDescending(p => p.Created).ThenByDescending(p => p.ID)
                .Take(take)
                .ToListAsync();
        }

        public async Task<SanPhamCNTB?> GetProductByIdAsync(int id)
        {
            return await _context.SanPhamCNTBs
                .FirstOrDefaultAsync(x => x.ID == id && x.LanguageId == 1 && x.StatusId == 3);
        }

        public async Task<List<SanPhamCNTB>> GetRelatedProductsAsync(int productId, int languageId, int take)
        {
            // Get category IDs for current product from junction table
            var catIds = await _context.SanPhamCNTBCategories
                .Where(x => x.SanPhamCNTBId == productId)
                .Select(x => x.CatId)
                .ToListAsync();

            if (!catIds.Any()) return new List<SanPhamCNTB>();

            // Find products in the same categories
            return await _context.SanPhamCNTBs
                .Where(p => _context.SanPhamCNTBCategories.Any(c => c.SanPhamCNTBId == p.ID && catIds.Contains(c.CatId))
                            && p.LanguageId == languageId
                            && p.StatusId == 3
                            && p.ID != productId)
                .OrderByDescending(p => p.Created).ThenByDescending(p => p.ID)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> GetProductCountByCategoryAsync(int catId, int? productType = null)
        {
            return await InCategory(catId, productType)
                .Where(p => p.StatusId == 3)
                .CountAsync();
        }

        public async Task<List<SanPhamCNTB>> GetPagedProductsByCategoryAsync(int catId, int page, int pageSize, int? productType = null)
        {
            return await InCategory(catId, productType)
                .Where(p => p.StatusId == 3)
                .OrderByDescending(p => p.Created).ThenByDescending(p => p.ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        private IQueryable<SanPhamCNTB> InCategory(int catId) =>
            _context.SanPhamCNTBs.Where(p =>
                _context.SanPhamCNTBCategories.Any(c => c.SanPhamCNTBId == p.ID && c.CatId == catId));

        // productType null = mọi loại (link lĩnh vực chung ở menu header)
        private IQueryable<SanPhamCNTB> InCategory(int catId, int? productType)
        {
            var q = InCategory(catId);
            return productType.HasValue ? q.Where(p => p.ProductType == productType.Value) : q;
        }

        // ── ProductType-scoped queries ─────────────────────────────────────────────

        public async Task<List<SanPhamCNTB>> GetNewProductsByProductTypeAsync(int productType, int take)
        {
            return await _context.SanPhamCNTBs
                .AsNoTracking()
                .Where(x => x.ProductType == productType && x.StatusId == 3)
                .OrderByDescending(x => x.Modified)
                .ThenByDescending(x => x.Created)
                .Take(take)
                .ToListAsync();
        }

        public async Task<List<SanPhamCNTB>> GetProductsByCategoryAndProductTypeAsync(
            int cateId, int productType, int languageId, int take)
        {
            return await InCategory(cateId)
                .Where(p => p.ProductType == productType
                            && p.StatusId == 3
                            && p.LanguageId == languageId)
                .OrderByDescending(p => p.Created).ThenByDescending(p => p.ID)
                .Take(take)
                .ToListAsync();
        }
    }
}
