using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using TPApp.Configuration;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Controllers.OpenApi
{
    /// <summary>Base cho các controller Open Data API (/api/v1).</summary>
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    [EnableRateLimiting(OpenApiConstants.RateLimitPolicy)]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public abstract class OpenApiControllerBase : ControllerBase
    {
        protected const int LangId = 1;

        private IOptions<OpenApiOptions>? _options;
        protected OpenApiOptions ApiOptions =>
            (_options ??= HttpContext.RequestServices.GetRequiredService<IOptions<OpenApiOptions>>()).Value;

        protected (int Page, int PageSize) NormalizePaging(int page, int pageSize) =>
            (Math.Max(1, page), Math.Clamp(pageSize, 1, ApiOptions.MaxPageSize));

        /// <summary>DB lưu giờ địa phương (UTC+7) → quy đổi nếu client gửi giờ UTC ("...Z").</summary>
        protected static DateTime? ToServerTime(DateTime? value) =>
            value?.Kind == DateTimeKind.Utc ? value.Value.ToLocalTime() : value;

        protected static PagedResult<T> Paged<T>(IReadOnlyList<T> data, int page, int pageSize, int total, DateTime serverTime) => new()
        {
            Data = data,
            Page = page,
            PageSize = pageSize,
            Total = total,
            HasMore = page * pageSize < total,
            ServerTime = serverTime,
        };

        protected ActionResult NotFoundProblem(string detail) =>
            Problem(detail: detail, statusCode: StatusCodes.Status404NotFound, title: "Not Found");
    }
}
