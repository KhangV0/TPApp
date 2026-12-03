using TPApp.Entities;
using TPApp.ViewModel;

namespace TPApp.Interfaces
{
    public interface IProductService
    {
        Task<List<SanPhamCNTB>> GetNewProductsAsync(int take);
        Task<List<SanPhamCNTB>> GetProductsByCategoryAsync(int catId, int languageId, int take);
        Task<SanPhamCNTB?> GetProductByIdAsync(int id);
        Task<List<SanPhamCNTB>> GetRelatedProductsAsync(int productId, int languageId, int take);
        Task<int> GetProductCountByCategoryAsync(int catId, int? productType = null);
        Task<List<SanPhamCNTB>> GetPagedProductsByCategoryAsync(int catId, int page, int pageSize, int? productType = null);

        // --- ProductType-scoped queries (CongNghe / ThietBi / SanPhamTriTue pages) ---
        Task<List<SanPhamCNTB>> GetNewProductsByProductTypeAsync(int productType, int take);
        Task<List<SanPhamCNTB>> GetProductsByCategoryAndProductTypeAsync(
            int cateId, int productType, int languageId, int take);
    }
}
