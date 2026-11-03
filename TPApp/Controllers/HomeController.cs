using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.RegularExpressions;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Interfaces;
using TPApp.Helpers;
using TPApp.ViewModel;

namespace TPApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IProductService _productService;
        private readonly IMemoryCache _cache;
        // Analytics section is now static — no analytics service needed
        private readonly string _mainDomain;
        
        // ===== CONSTANT =====
        private static readonly int[] TinSuKienMenus = { 44, 72, 83, 46 };
        private const int VIDEO_MENU_ID = 71;
        private const int YEU_CAU_MENU_ID = 67;

        public HomeController(
            AppDbContext context,
            IProductService productService,
            IMemoryCache cache,
            IOptions<AppSettings> appSettings)
        {
            _context          = context;
            _productService   = productService;
            _cache            = cache;
            _mainDomain       = appSettings.Value.MainDomain;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var lang = HttpContext.Session.GetInt32("LanguageId") ?? 1;
            var cacheKey = $"home:index:{lang}:{_mainDomain}";
            var data = await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3);
                entry.SlidingExpiration = TimeSpan.FromMinutes(1);

                return new HomeIndexCacheVm
                {
                    TinSuKien = LoadTinSuKien(),
                    VideoCongNghe = LoadVideoCongNghe(),
                    YeuCauCongNghe = LoadYeuCauCongNghe(),
                    NewProducts = await _productService.GetNewProductsAsync(12)
                };
            }) ?? new HomeIndexCacheVm();

            var model = new HomeViewModel
            {
                CongNgheMoiCapNhatHtml = "", 
                ProductCNMoiCapNhatHtml = "",
                TinSuKien = data.TinSuKien, 
                VideoCongNghe = data.VideoCongNghe,
                YeuCauCongNghe = data.YeuCauCongNghe
            };

            // Single query — NewTech uses first 10, NewProducts uses all 12
            ViewBag.NewTech     = data.NewProducts.Take(10).ToList();
            ViewBag.NewProducts = data.NewProducts;

            return View(model);
        }

        // ================= TIN SU KIEN =================
        private List<TinSuKienTabVm> LoadTinSuKien()
        {
            var menus = _context.Menus
                .AsNoTracking()
                .Where(x => TinSuKienMenus.Contains(x.MenuId))
                .OrderBy(x => x.Sort)
                .ToList();

            var menuIds = menus.Select(x => x.MenuId).ToList();
            var childIdsByParent = _context.Menus
                .AsNoTracking()
                .Where(x => x.ParentId.HasValue && menuIds.Contains(x.ParentId.Value))
                .Select(x => new { ParentId = x.ParentId!.Value, x.MenuId })
                .ToList()
                .GroupBy(x => x.ParentId)
                .ToDictionary(x => x.Key, x => x.Select(i => i.MenuId).ToList());

            var result = new List<TinSuKienTabVm>();

            foreach (var m in menus)
            {
                childIdsByParent.TryGetValue(m.MenuId, out var childIds);
                childIds ??= new List<int>();

                var items = _context.Contents
                    .AsNoTracking()
                    .Where(x => (x.MenuId == m.MenuId || childIds.Contains(x.MenuId ?? 0))
                             && x.StatusId == 3)
                    .OrderByDescending(x => x.PublishedDate)
                    .Take(6)
                    .Select(x => new TinSuKienItemVm
                    {
                        Title = x.Title,
                        Description = x.Description,
                        ImageUrl = ProductController.CookedImageURL("460-275", x.Image, _mainDomain),
                        Link = $"{_mainDomain}{x.MenuId}/{x.QueryString}-{x.Id}.html"
                    })
                    .ToList();

                result.Add(new TinSuKienTabVm
                {
                    MenuId = m.MenuId,
                    Title = m.Title,
                    Items = items
                });
            }

            return result;
        }

        // ================= VIDEO =================
        private List<VideoVm> LoadVideoCongNghe()
        {
            var childIds = uspSelectSubMenu(VIDEO_MENU_ID);

            return _context.Contents
                .AsNoTracking()
                .Where(x => (x.MenuId == VIDEO_MENU_ID || childIds.Contains(x.MenuId ?? 0))
                         && x.StatusId == 3)
                .OrderByDescending(x => x.PublishedDate)
                .Take(9)
                .Select(x => new VideoVm
                {
                    Title = x.Title,
                    VideoUrl = ExtractYouTubeUrl(x.Description),
                    ImageUrl = ProductController.CookedImageURL("460-275", x.Image, _mainDomain),
                    Link = $"{_mainDomain}{x.MenuId}/{x.QueryString}-{x.Id}.html"
                })
                .ToList();
        }

        // ================= YEU CAU =================
        private YeuCauCongNgheVm LoadYeuCauCongNghe()
        {
            var childIds = uspSelectSubMenu(YEU_CAU_MENU_ID);

            var list = _context.ContentsYeuCaus
                .AsNoTracking()
                .Where(x => (x.MenuId == YEU_CAU_MENU_ID || childIds.Contains(x.MenuId ?? 0))
                         && x.StatusId == 3)
                .OrderByDescending(x => x.PublishedDate)
                .Take(6)
                .ToList();

            return new YeuCauCongNgheVm
            {
                Title = "Yêu cầu công nghệ",
                // Passing _mainDomain to MapYeuCau via closure or change method
                // LINQ Select with method group `MapYeuCau` won't work if MapYeuCau needs instance state _mainDomain.
                // Changing to lambda.
                Col1 = list.Take(3).Select(x => MapYeuCau(x)).ToList(),
                Col2 = list.Skip(3).Take(3).Select(x => MapYeuCau(x)).ToList()
            };
        }
        
        // Static Helpers preserved/Adapted
        // ... (CookedImageURL removed as we use ProductController's or Common) ...
        // Keeping unique ones.

        public static string ExtractYouTubeUrl(string? desc)
        {
            if (string.IsNullOrEmpty(desc)) return "";
            var idx = desc.IndexOf("https://www.youtube.com", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return "";
            var end = desc.IndexOf("\"", idx);
            return end < 0 ? "" : desc.Substring(idx, end - idx);
        }

        // ================= DATA HELPERS =================
        private List<int> uspSelectSubMenu(int parentId)
        {
            return _context.Menus
                .AsNoTracking()
                .Where(x => x.ParentId == parentId)
                .Select(x => x.MenuId)
                .ToList();
        }

        private YeuCauItemVm MapYeuCau(ContentsYeuCau x)
        {
            return new YeuCauItemVm
            {
                Title = x.Title,
                Viewed = x.Viewed,
                ImageUrl = ProductController.CookedImageURL("254-170", x.Image, _mainDomain),
                Link = $"{_mainDomain}{x.MenuId}/yeu-cau/{x.QueryString}-{x.Id}.html"
            };
        }
        // ================= DASHBOARD HỢP ĐỒNG =================
        private sealed class HomeIndexCacheVm
        {
            public List<TinSuKienTabVm> TinSuKien { get; set; } = new();
            public List<VideoVm> VideoCongNghe { get; set; } = new();
            public YeuCauCongNgheVm YeuCauCongNghe { get; set; } = new();
            public List<SanPhamCNTB> NewProducts { get; set; } = new();
        }

        public IActionResult ContractDashboard()
        {
            return View();
        }

        // ================= DASHBOARD KẾT NỐI CUNG CẦU =================
        public IActionResult ConnectionDashboard()
        {
            return View();
        }

        public IActionResult PersonalizedTechnologyLandscape()
        {
            return View();
        }
    }
}
