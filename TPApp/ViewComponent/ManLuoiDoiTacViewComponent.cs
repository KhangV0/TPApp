using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TPApp.Data;
using TPApp.Entities;

namespace TPApp.ViewComponents
{
    public class ManLuoiDoiTacVm
    {
        public List<ImageAdver> SanGiaoDich { get; set; } = new();  // Subject = 2
        public List<ImageAdver> DonViTuVan { get; set; } = new();   // Subject = 3
        public List<ImageAdver> DoiTac { get; set; } = new();       // Subject = 5
    }

    public class ManLuoiDoiTacViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ManLuoiDoiTacViewComponent(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lang = HttpContext.Session.GetInt32("LanguageId") ?? 1;

            var allItems = await _cache.GetOrCreateAsync($"home:partners:{lang}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3);
                entry.SlidingExpiration = TimeSpan.FromMinutes(1);

                return await _context.ImageAdvers
                    .AsNoTracking()
                    .Where(x =>
                        x.StatusID == 3 &&
                        x.LanguageID == lang &&
                        (x.Subject == 2 || x.Subject == 3 || x.Subject == 5))
                    .OrderBy(x => x.Sort)
                    .ThenByDescending(x => x.Created)
                    .ToListAsync();
            }) ?? new List<ImageAdver>();

            var vm = new ManLuoiDoiTacVm
            {
                SanGiaoDich = allItems.Where(x => x.Subject == 2).ToList(),
                DonViTuVan  = allItems.Where(x => x.Subject == 3).ToList(),
                DoiTac      = allItems.Where(x => x.Subject == 5).ToList()
            };

            return View(vm);
        }
    }
}
