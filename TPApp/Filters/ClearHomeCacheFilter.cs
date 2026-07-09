using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using TPApp.Helpers;

namespace TPApp.Filters
{
    public class ClearHomeCacheFilter : IAsyncActionFilter
    {
        private readonly IMemoryCache _cache;
        private readonly string _mainDomain;
        private readonly int _siteId;

        public ClearHomeCacheFilter(IMemoryCache cache, IOptions<AppSettings> appSettings, IConfiguration configuration)
        {
            _cache = cache;
            // Use same source as HomeController to guarantee key matches exactly
            _mainDomain = appSettings.Value.MainDomain;
            _siteId = int.TryParse(configuration["AppSettings:SiteId"], out var id) ? id : 1;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Execute the action first
            var executedContext = await next();

            // Only clear cache if the action executed successfully without exceptions
            // and it is a POST request (data modification like Create, Edit, Delete, ToggleActivate)
            if (executedContext.Exception == null && context.HttpContext.Request.Method == "POST")
            {
                var actionName = context.ActionDescriptor.RouteValues["action"]?.ToLower();
                
                // Typical modifying actions in CMS
                if (actionName == "create" || actionName == "edit" || 
                    actionName == "delete" || actionName == "toggleactivate" || 
                    actionName == "quickconfig")
                {
                    // Clear homepage caches for both languages
                    _cache.Remove($"home:index:1:{_mainDomain}");
                    _cache.Remove($"home:index:2:{_mainDomain}");

                    // Clear Hero Banner & Partner caches
                    _cache.Remove($"home:hero:{_siteId}:1");
                    _cache.Remove($"home:hero:{_siteId}:2");
                    _cache.Remove("home:partners:1");
                    _cache.Remove("home:partners:2");
                    _cache.Remove("home:analytics:v1");
                }
            }
        }
    }
}
