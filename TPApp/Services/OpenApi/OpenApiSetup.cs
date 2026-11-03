using System.Diagnostics;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using TPApp.Configuration;
using TPApp.Entities;
using TPApp.Interfaces;

namespace TPApp.Services.OpenApi
{
    /// <summary>
    /// Đăng ký và pipeline cho Open Data API (/api/v1) cấp cho bên thứ 3
    /// (Thỏa thuận hợp tác Sở KH&amp;CN TP.HCM – Lâm Đồng, Điều 6.3).
    /// Xác thực: HTTP Basic (client_id / client_secret cấp trong CMS) trên mỗi request.
    /// </summary>
    public static class OpenApiSetup
    {
        private const string ClientItemKey = "OpenApi.Client";
        private const int FallbackRequestsPerMinute = 60;

        public static IServiceCollection AddOpenDataApi(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpenApiOptions>(configuration.GetSection(OpenApiOptions.SectionName));
            services.AddScoped<IApiClientService, ApiClientService>();
            services.AddScoped<OpenDataLookupService>();
            services.AddSingleton<ApiRequestLogQueue>();
            services.AddHostedService<BackgroundServices.ApiRequestLogWriter>();

            // ── Basic auth: scheme riêng, KHÔNG đổi scheme mặc định (cookie Identity) ──
            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, ApiBasicAuthenticationHandler>(OpenApiConstants.Scheme, _ => { });

            // ── Authorization: mỗi nhóm dữ liệu (scope) 1 policy ──
            services.AddAuthorization(options =>
            {
                foreach (var scope in OpenApiConstants.Scopes.All)
                {
                    options.AddPolicy(OpenApiConstants.PolicyFor(scope), p => p
                        .AddAuthenticationSchemes(OpenApiConstants.Scheme)
                        .RequireAuthenticatedUser()
                        .RequireAssertion(ctx => HasScope(ctx.User, scope)));
                }
                options.AddPolicy(OpenApiConstants.Policies.AnyClient, p => p
                    .AddAuthenticationSchemes(OpenApiConstants.Scheme)
                    .RequireAuthenticatedUser()
                    .RequireClaim(OpenApiConstants.ClaimClientId));
            });

            // ── Rate limit theo tài khoản (giới hạn cấu hình trong CMS) ──
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (ctx, _) =>
                {
                    ctx.HttpContext.Response.Headers.RetryAfter = "60";
                    await WriteProblemAsync(ctx.HttpContext, StatusCodes.Status429TooManyRequests,
                        "Too Many Requests", "Vượt giới hạn số request mỗi phút. Vui lòng thử lại sau.");
                };
                options.AddPolicy(OpenApiConstants.RateLimitPolicy, http =>
                {
                    if (http.Items[ClientItemKey] is ApiClientStatus status)
                    {
                        // Key chứa cả limit → đổi limit trong CMS có hiệu lực ngay (partition mới).
                        return RateLimitPartition.GetFixedWindowLimiter(
                            $"client:{status.ClientId}:{status.RateLimitPerMinute}",
                            _ => FixedWindow(status.RateLimitPerMinute));
                    }
                    var ip = http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter($"ip:{ip}", _ => FixedWindow(FallbackRequestsPerMinute));
                });
            });

            // ── Swagger (/api/docs) — chỉ hiển thị nhóm v1 ──
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Techport Open Data API",
                    Version = "v1",
                    Description = "API chia sẻ dữ liệu Sàn giao dịch công nghệ (công nghệ, thiết bị, nhà cung ứng, chuyên gia) " +
                                  "theo thỏa thuận hợp tác liên kết dữ liệu giữa các Sở KH&CN. " +
                                  "Mỗi request gửi kèm tên đăng nhập (client_id) và mật khẩu (client_secret) " +
                                  "theo chuẩn HTTP Basic: Authorization: Basic base64(client_id:client_secret).",
                });
                c.DocInclusionPredicate((doc, api) => api.GroupName == doc);
                c.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "basic",
                    Description = "Username = client_id, Password = client_secret (cấp trong CMS)",
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Basic" } }] = Array.Empty<string>(),
                });
                var xml = Path.Combine(AppContext.BaseDirectory, "TPApp.xml");
                if (File.Exists(xml)) c.IncludeXmlComments(xml);
            });

            return services;
        }

        /// <summary>Gắn ngay trước UseRouting: Swagger UI, xử lý lỗi JSON và ghi log cho /api/v1.</summary>
        public static IApplicationBuilder UseOpenDataApiEdge(this IApplicationBuilder app)
        {
            app.UseSwagger(c => c.RouteTemplate = "api/docs/{documentName}/swagger.json");
            app.UseSwaggerUI(c =>
            {
                c.RoutePrefix = "api/docs";
                c.SwaggerEndpoint("/api/docs/v1/swagger.json", "Techport Open Data API v1");
                c.DocumentTitle = "Techport Open Data API";
            });

            app.UseWhen(IsOpenApiRequest, branch =>
            {
                branch.Use(LogRequestAsync);
                // Không lộ stack trace ra bên ngoài (kể cả khi site đang bật DeveloperExceptionPage).
                branch.UseExceptionHandler(eh => eh.Run(ctx =>
                {
                    var ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
                    ctx.RequestServices.GetRequiredService<ILoggerFactory>()
                        .CreateLogger("OpenApi").LogError(ex, "Open API error {Path}", ctx.Request.Path);
                    return WriteProblemAsync(ctx, StatusCodes.Status500InternalServerError,
                        "Internal Server Error", "Có lỗi xảy ra phía máy chủ.");
                }));
            });
            return app;
        }

        private static bool IsOpenApiRequest(HttpContext ctx) =>
            ctx.Request.Path.StartsWithSegments(OpenApiConstants.PathPrefix, StringComparison.OrdinalIgnoreCase);

        private static async Task LogRequestAsync(HttpContext ctx, Func<Task> next)
        {
            var sw = Stopwatch.StartNew();
            var statusCode = 500;
            try
            {
                await next();
                statusCode = ctx.Response.StatusCode;
            }
            finally
            {
                sw.Stop();
                var query = ctx.Request.QueryString.Value;
                ctx.RequestServices.GetRequiredService<ApiRequestLogQueue>().Enqueue(new ApiRequestLog
                {
                    ApiClientId = (ctx.Items[ClientItemKey] as ApiClientStatus)?.Id,
                    Method = ctx.Request.Method,
                    Path = Truncate(ctx.Request.Path.Value ?? "", 500),
                    QueryString = string.IsNullOrEmpty(query) ? null : Truncate(query, 1000),
                    StatusCode = statusCode,
                    DurationMs = (int)sw.ElapsedMilliseconds,
                    ClientIp = ctx.Connection.RemoteIpAddress?.ToString(),
                    Created = DateTime.Now,
                });
            }
        }

        /// <summary>Gắn client đã xác thực vào request (cho rate limit và log).</summary>
        public static void SetCurrentClient(HttpContext ctx, ApiClientStatus status) => ctx.Items[ClientItemKey] = status;

        private static bool HasScope(System.Security.Claims.ClaimsPrincipal user, string scope) =>
            user.FindAll(OpenApiConstants.ClaimScope)
                .SelectMany(c => OpenApiConstants.SplitList(c.Value))
                .Contains(scope, StringComparer.OrdinalIgnoreCase);

        private static FixedWindowRateLimiterOptions FixedWindow(int permitLimit) => new()
        {
            PermitLimit = Math.Max(1, permitLimit),
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        };

        private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

        public static Task WriteProblemAsync(HttpContext ctx, int status, string title, string detail)
        {
            if (ctx.Response.HasStarted) return Task.CompletedTask;
            ctx.Response.StatusCode = status;
            return ctx.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = status, Title = title, Detail = detail },
                options: null, contentType: "application/problem+json");
        }
    }
}
