using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TPApp.Data;
using TPApp.Entities;

namespace TPApp.ViewComponents
{
    public class HeroBannerViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public HeroBannerViewComponent(AppDbContext context, IConfiguration configuration, IMemoryCache cache)
        {
            _context = context;
            _configuration = configuration;
            _cache = cache;
        }

        private int GetSiteId() =>
            int.TryParse(_configuration["AppSettings:SiteId"], out var id) ? id : 1;

        /// <summary>
        /// Load hero banner slides from ImageAdver with Subject = 1, filtered by SiteId
        /// </summary>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lang = HttpContext.Session.GetInt32("LanguageId") ?? 1;
            var siteId = GetSiteId();

            var items = await _cache.GetOrCreateAsync($"home:hero:{siteId}:{lang}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3);
                entry.SlidingExpiration = TimeSpan.FromMinutes(1);

                return await _context.ImageAdvers
                    .AsNoTracking()
                    .Where(x =>
                        x.StatusID == 3 &&
                        x.Subject == 1 &&
                        x.LanguageID == lang &&
                        (x.SiteId == null || x.SiteId == siteId))
                    .OrderBy(x => x.Sort)
                    .ToListAsync();
            }) ?? new List<ImageAdver>();

            return View(items);
        }
    }
}
