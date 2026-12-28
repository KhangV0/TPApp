using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using TPApp.Data;
using TPApp.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

// Increase form value limits for CKEditor content with embedded images
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.ValueLengthLimit = 50 * 1024 * 1024;   // 50 MB per value
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 MB total
});

// Increase Kestrel max request body size
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50 MB
});
builder.Services.AddMemoryCache();
builder.Services.AddScoped<TPApp.Services.IWorkflowService, TPApp.Services.WorkflowService>();
builder.Services.AddScoped<TPApp.Services.INotificationQueueService, TPApp.Services.NotificationQueueService>();

// Cho phép lấy HttpContext trong Razor
builder.Services.AddHttpContextAccessor();

// --- Session cần đăng ký ---
builder.Services.AddDistributedMemoryCache(); // Lưu session trên memory
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptions => sqlServerOptions.UseCompatibilityLevel(120)
    )
);


// --- Configuration ---
builder.Services.Configure<TPApp.Helpers.AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<TPApp.Configuration.FeatureFlags>(builder.Configuration.GetSection("FeatureFlags"));
builder.Services.Configure<TPApp.Configuration.DashboardJobOptions>(builder.Configuration.GetSection(TPApp.Configuration.DashboardJobOptions.SectionName));
builder.Services.Configure<TPApp.Configuration.OtpSettings>(builder.Configuration.GetSection(TPApp.Configuration.OtpSettings.SectionName));

// In-process memory cache (used by HomeAnalyticsService)
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

// --- Identity Configuration ---
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    // Configure Identity options
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = false; 
    options.SignIn.RequireConfirmedAccount = false;
})
.AddSignInManager<SignInManager<ApplicationUser>>() // Add SignInManager for cookie handling
.AddUserStore<TPApp.Services.ApplicationUserStore>() // Use Custom Store
.AddDefaultTokenProviders();

// Tối ưu hóa tốc độ Login/Logout
builder.Services.Configure<PasswordHasherOptions>(options =>
{
    // Giảm số vòng lặp PBKDF2 để tăng tốc độ Hash/Verify (mặc định .NET 8 là 600,000 -> rất chậm)
    options.IterationCount = 10000;
});
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    // Tăng thời gian cache xác thực SecurityStamp để tránh query DB liên tục mỗi request (kể cả lúc Logout)
    options.ValidationInterval = TimeSpan.FromMinutes(30);
});

// Add Authentication Cookie
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/dang-nhap.html";
    options.LogoutPath = "/dang-ky.html"; // Or logout logic
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "TPApp.Identity";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;

    // For AJAX/fetch requests: return 401 instead of redirecting to login page
    options.Events.OnRedirectToLogin = ctx =>
    {
        var isAjax = ctx.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
                  || ctx.Request.Headers["Accept"].ToString().Contains("application/json");
        if (isAjax)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/json";
            return ctx.Response.WriteAsync("{\"success\":false,\"message\":\"Unauthorized\"}");
        }
        ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

// --- CMS Authorization ---
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CmsAccess", policy =>
        policy.Requirements.Add(new TPApp.Authorization.CmsAdminRequirement()));
});
builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, TPApp.Authorization.CmsAdminHandler>();
builder.Services.AddScoped<TPApp.Interfaces.ICmsAccessService, TPApp.Services.CmsAccessService>();
builder.Services.AddScoped<TPApp.Interfaces.ICntbMasterService, TPApp.Services.CntbMasterService>();

// --- Open Data API (/api/v1) cho bên thứ 3: Basic auth riêng, rate limit, log, Swagger (/api/docs) ---
TPApp.Services.OpenApi.OpenApiSetup.AddOpenDataApi(builder.Services, builder.Configuration);

// --- Nhận tin từ sàn đối tác (Sàn Cần Thơ) — mặc định tắt lịch tự động ---
builder.Services.Configure<TPApp.Configuration.PartnerSyncOptions>(builder.Configuration.GetSection(TPApp.Configuration.PartnerSyncOptions.SectionName));
builder.Services.AddScoped<Microsoft.Extensions.Options.IConfigureOptions<TPApp.Configuration.PartnerSyncOptions>, TPApp.Services.PartnerSync.PartnerSyncOptionsSetup>();
builder.Services.AddHttpClient(TPApp.Services.PartnerSync.PartnerApiClient.HttpClientName, c => c.Timeout = TimeSpan.FromSeconds(60))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddScoped<TPApp.Services.PartnerSync.PartnerApiClient>();
builder.Services.AddScoped<TPApp.Services.PartnerSync.PartnerSyncService>();
builder.Services.AddSingleton<TPApp.BackgroundServices.PartnerSyncTrigger>();
builder.Services.AddHostedService<TPApp.BackgroundServices.PartnerSyncWorker>();

// --- Services ---
builder.Services.AddScoped<TPApp.Services.IExcelExportService, TPApp.Services.ExcelExportService>();
builder.Services.AddScoped<TPApp.Interfaces.IProductService, TPApp.Services.ProductService>();
builder.Services.AddScoped<TPApp.Interfaces.IDashboardService, TPApp.Services.DashboardService>();
builder.Services.AddScoped<TPApp.Interfaces.IAdminDashboardService, TPApp.Services.AdminDashboardService>();
builder.Services.AddScoped<TPApp.Interfaces.IHomeAnalyticsService, TPApp.Services.HomeAnalyticsService>();
builder.Services.AddScoped<TPApp.Interfaces.IAccountService, TPApp.Services.AccountService>();
builder.Services.AddScoped<TPApp.Interfaces.IProjectService, TPApp.Services.ProjectService>();

// Chat System
builder.Services.AddScoped<TPApp.Interfaces.IChatService, TPApp.Services.ChatService>();

// Generic Entity Action Engine
builder.Services.AddScoped<TPApp.Services.IEntityOwnershipResolver, TPApp.Services.EntityOwnershipResolver>();
builder.Services.AddScoped<TPApp.Interfaces.IEntityActionService, TPApp.Services.EntityActionService>();

// E-Sign Services
builder.Services.AddScoped<TPApp.Interfaces.IESignGateway, TPApp.Services.ESignGateway>();

// Permission System
builder.Services.AddScoped<TPApp.Interfaces.IPermissionService, TPApp.Services.PermissionService>();

// Seller Workflow Services
builder.Services.AddScoped<TPApp.Interfaces.IInvitationService, TPApp.Services.InvitationService>();
builder.Services.AddScoped<TPApp.Interfaces.IProposalService, TPApp.Services.ProposalService>();
builder.Services.AddScoped<TPApp.Interfaces.ISelectionService, TPApp.Services.SelectionService>();
builder.Services.AddScoped<TPApp.Interfaces.IScoringService, TPApp.Services.ScoringService>();
builder.Services.AddScoped<TPApp.Interfaces.IProjectMemberService, TPApp.Services.ProjectMemberService>();
builder.Services.AddScoped<TPApp.Interfaces.IOtpEmailService, TPApp.Services.OtpEmailService>();
builder.Services.AddScoped<TPApp.Interfaces.ISmsSender, TPApp.Services.StubSmsSender>();
builder.Services.AddScoped<TPApp.Interfaces.ILegalReviewService, TPApp.Services.LegalReviewService>();

// Step 6+7: Contract & Digital Signing Services
builder.Services.AddScoped<TPApp.Interfaces.IHashService,              TPApp.Services.HashService>();
builder.Services.AddScoped<TPApp.Interfaces.IContractAuditService,     TPApp.Services.ContractAuditService>();
builder.Services.AddScoped<TPApp.Interfaces.IContractApprovalService,  TPApp.Services.ContractApprovalService>();
builder.Services.AddScoped<TPApp.Interfaces.IContractService,          TPApp.Services.ContractService>();
builder.Services.AddScoped<TPApp.Interfaces.IContractSigningService,   TPApp.Services.ContractSigningService>();
builder.Services.AddScoped<TPApp.Interfaces.IVerificationService,      TPApp.Services.VerificationService>();
builder.Services.AddScoped<TPApp.Services.PdfSigningService>();  // iText7 visible signature embedding
builder.Services.AddScoped<TPApp.Services.HtmlToPdfService>();   // iText7 HTML→PDF for contracts without uploaded file

// CA signing provider adapters (resolved by name via factory)
builder.Services.AddScoped<TPApp.Interfaces.ISigningProvider, TPApp.Services.Signing.VnptSigningProvider>();
builder.Services.AddScoped<TPApp.Interfaces.ISigningProvider, TPApp.Services.Signing.FptSigningProvider>();
builder.Services.AddScoped<TPApp.Interfaces.ISigningProvider, TPApp.Services.Signing.ViettelSigningProvider>();
builder.Services.AddScoped<TPApp.Services.ISigningProviderFactory, TPApp.Services.SigningProviderFactory>();
builder.Services.AddHttpClient(); // IHttpClientFactory for CA provider adapters (stub auto-callback, real API calls)


// --- AI Semantic Matching Services ---
builder.Services.AddMemoryCache();

// Infrastructure layer
builder.Services.AddHttpClient<TPApp.Infrastructure.AI.IEmbeddingService, TPApp.Infrastructure.AI.OpenAIEmbeddingService>();
builder.Services.AddScoped<TPApp.Infrastructure.Repositories.IEmbeddingRepository, TPApp.Infrastructure.Repositories.EmbeddingRepository>();
builder.Services.AddScoped<TPApp.Infrastructure.Repositories.ISearchLogRepository, TPApp.Infrastructure.Repositories.SearchLogRepository>();

// Application layer
builder.Services.AddScoped<TPApp.Application.Services.IAISupplierMatchingService, TPApp.Application.Services.AISupplierMatchingService>();
builder.Services.AddScoped<TPApp.Application.Services.IProductEmbeddingService, TPApp.Application.Services.ProductEmbeddingService>();
builder.Services.AddScoped<TPApp.Application.Services.ISearchService, TPApp.Application.Services.SearchService>();

// Background service
builder.Services.AddHostedService<TPApp.BackgroundServices.ProductEmbeddingUpdaterService>();

// --- Notification System ---
builder.Services.AddScoped<TPApp.Interfaces.ISystemParameterService, TPApp.Services.SystemParameterService>();
builder.Services.AddScoped<TPApp.Interfaces.IEmailSender, TPApp.Services.GmailEmailSender>();
builder.Services.AddScoped<TPApp.Interfaces.ISmsSender, TPApp.Services.StubSmsSender>(); // Twilio replaced with stub — add Twilio back when SMS is needed
builder.Services.AddScoped<TPApp.Interfaces.INotificationProcessor, TPApp.Services.NotificationProcessor>();
builder.Services.AddHostedService<TPApp.BackgroundServices.NotificationWorker>();
builder.Services.AddHostedService<TPApp.BackgroundServices.DashboardBackgroundService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
// ⚠️ TẠM THỜI BẬT DEBUG — nhớ revert lại sau khi tìm xong lỗi
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseDeveloperExceptionPage(); // 👈 DEBUG tạm thời
    // app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        const int cacheSeconds = 60 * 60 * 24 * 30;
        ctx.Context.Response.Headers.CacheControl = $"public,max-age={cacheSeconds}";
    }
});

// Open Data API: Swagger UI + log + lỗi dạng JSON (không lộ stack trace) cho /api/v1
TPApp.Services.OpenApi.OpenApiSetup.UseOpenDataApiEdge(app);

app.UseRouting();

// --- Bắt buộc: UseSession phải nằm ở đây ---
app.UseSession();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Rate limit Open Data API — phải sau UseAuthorization để biết client nào đang gọi
app.UseRateLimiter();

// SignalR Hub
app.MapHub<TPApp.Hubs.NotificationHub>("/notificationHub");


// --- CMS Area Route (MUST be before all other routes) ---
app.MapAreaControllerRoute(
    name: "cms",
    areaName: "Cms",
    pattern: "cms/{controller=Dashboard}/{action=Index}/{id?}"
);

// --- Custom Routes (Moved from Controllers) ---

// 1. Product Routes — each URL maps to its own dedicated action
app.MapControllerRoute(
    name: "product_cong_nghe",
    pattern: "cong-nghe.html",
    defaults: new { controller = "Product", action = "CongNghe" }
);

app.MapControllerRoute(
    name: "product_thiet_bi",
    pattern: "thiet-bi.html",
    defaults: new { controller = "Product", action = "ThietBi" }
);

app.MapControllerRoute(
    name: "product_sp_tri_tue",
    pattern: "tai-san-tri-tue.html",
    defaults: new { controller = "Product", action = "TaiSanTriTue" }
);


app.MapControllerRoute(
    name: "product_detail",
    pattern: "{menu:int}-cong-nghe-thiet-bi/{typeId:int}/{slug}-{id:int}.html",
    defaults: new { controller = "Product", action = "Detail" }
);

app.MapControllerRoute(
    name: "product_category",
    pattern: "2-ds-cong-nghe-thiet-bi/{slug}-{cateId:int}.html",
    defaults: new { controller = "Product", action = "ProductByCate" }
);

app.MapControllerRoute(
    name: "product_add_cart",
    pattern: "cart/add/{id:int}",
    defaults: new { controller = "Product", action = "AddToCart" }
);

// 2. TimKiemDoiTac Routes
app.MapControllerRoute(
    name: "tkdt_index",
    pattern: "tim-kiem-doi-tac-11.html",
    defaults: new { controller = "TimKiemDoiTac", action = "Index" }
);

app.MapControllerRoute(
    name: "tkdt_detail",
    pattern: "11-tim-kiem-doi-tac/{slug}-{id}.html",
    defaults: new { controller = "TimKiemDoiTac", action = "Detail" }
);

app.MapControllerRoute(
    name: "tkdt_category",
    pattern: "11-ds-tim-kiem-doi-tac/{slug}-{cateId}.html",
    defaults: new { controller = "TimKiemDoiTac", action = "List" }
);

// 3. TiemLucKHCN Routes
app.MapControllerRoute(
    name: "tiemluc_index",
    pattern: "tiem-luc-KHCN.html",
    defaults: new { controller = "TiemLucKHCN", action = "Index" }
);

// 4. NhuCauCongNghe Routes
app.MapControllerRoute(
    name: "nhucau_dang",
    pattern: "yeu-cau-cong-nghe-67.html",
    defaults: new { controller = "Nhucaucongnghe", action = "CateTechNeeds", menuId = 67 }
);

app.MapControllerRoute(
    name: "nhucau_thanks",
    pattern: "page/thanks",
    defaults: new { controller = "Nhucaucongnghe", action = "Thanks" }
);

app.MapControllerRoute(
    name: "nhucau_detail",
    pattern: "{menuId:int}/yeu-cau/{slug}-{id:int}.html",
    defaults: new { controller = "Nhucaucongnghe", action = "Detail" }
);

// 5. News Routes
app.MapControllerRoute(
    name: "news_menu",
    pattern: "{queryString:regex(^(tin-su-kien|hoi-thao-trinh-dien-cong-nghe|bao-cao-phan-tich-xu-huong-cong-nghe|giai-phap-cong-nghe|mo-hinh-cong-nghe)$)}-{menuId:int}.html",
    defaults: new { controller = "News", action = "Category" }
);

app.MapControllerRoute(
    name: "news_detail",
    pattern: "{menuId:int}/{queryString}-{id:long}.html",
    defaults: new { controller = "News", action = "Detail" }
);

// 6. Menus Routes (Gioi thieu, quy dinh)
app.MapControllerRoute(
    name: "menu_detail",
    pattern: "{queryString:regex(^gioi-thieu-chung|quy-dinh-chung$)}-{menuId:int}.html",
    defaults: new { controller = "Menu", action = "Detail" }
);

// 7. Forum Routes
app.MapControllerRoute(
    name: "forum_index",
    pattern: "thao-luan.html",
    defaults: new { controller = "Forum", action = "Index" }
);

app.MapControllerRoute(
    name: "forum_detail",
    pattern: "chi-tiet-thao-luan-{id}.html",
    defaults: new { controller = "Forum", action = "Detail" }
);

app.MapControllerRoute(
    name: "forum_category",
    pattern: "thao-luan-{linhvuc:int}-{parentid:int}.html",
    defaults: new { controller = "Forum", action = "Index" }
);

app.MapControllerRoute(
    name: "feedback_index",
    pattern: "lien-he-74.html",
    defaults: new { controller = "Feedback", action = "Index" }
);

// 8. Auth Routes
app.MapControllerRoute(
    name: "login_page",
    pattern: "dang-nhap.html",
    defaults: new { controller = "Account", action = "Login" }
);

app.MapControllerRoute(
    name: "register_page",
    pattern: "dang-ky.html",
    defaults: new { controller = "Account", action = "Register" }
);


// 9. ChuyenGia Routes
app.MapControllerRoute(
    name: "chuyen_gia_index",
    pattern: "chuyen-gia.html",
    defaults: new { controller = "ChuyenGia", action = "Index" }
);

app.MapControllerRoute(
    name: "nha_cung_ung_index",
    pattern: "nha-cung-ung.html",
    defaults: new { controller = "NhaCungUng", action = "Index" }
);

// 301 Redirect — old DichVuTuVan list pages
app.MapGet("8-dich-vu-tu-van.html", ctx =>
{
    ctx.Response.Redirect("/chuyen-gia.html", permanent: true);
    return Task.CompletedTask;
});
app.MapGet("8-dich-vu-cung-ung.html", ctx =>
{
    ctx.Response.Redirect("/nha-cung-ung.html", permanent: true);
    return Task.CompletedTask;
});

// Video routes — /video và /video.html cùng trỏ vào VideoController.Index
app.MapControllerRoute(
    name: "video_html",
    pattern: "video.html",
    defaults: new { controller = "Video", action = "Index" }
);
app.MapControllerRoute(
    name: "video_clean",
    pattern: "video",
    defaults: new { controller = "Video", action = "Index" }
);

// 10. Dashboard Routes (public)
app.MapControllerRoute(
    name: "contract_dashboard",
    pattern: "hop-dong-ky-ket.html",
    defaults: new { controller = "Home", action = "ContractDashboard" }
);

app.MapControllerRoute(
    name: "connection_dashboard",
    pattern: "ket-noi-cung-cau.html",
    defaults: new { controller = "Home", action = "ConnectionDashboard" }
);

app.MapControllerRoute(
    name: "dang_ky_nha_cung_ung",
    pattern: "dang-ky-nha-cung-ung.html",
    defaults: new { controller = "DangKyNhaCungUng", action = "DangKy" }
);

app.MapControllerRoute(
    name: "dang_ky_tu_van",
    pattern: "dang-ky-tu-van.html",
    defaults: new { controller = "DangKyTuVan", action = "DangKy" }
);

app.MapControllerRoute(
    name: "quan_ly_san_pham",
    pattern: "quan-ly-san-pham.html",
    defaults: new { controller = "QuanLySanPham", action = "Index" }
);

app.MapControllerRoute(
    name: "quan_ly_san_pham_cong_nghe_tao_moi",
    pattern: "quan-ly-san-pham/cong-nghe/tao-moi",
    defaults: new { controller = "QuanLySanPham", action = "TaoMoiCongNghe" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_thiet_bi_tao_moi",
    pattern: "quan-ly-san-pham/thiet-bi/tao-moi",
    defaults: new { controller = "QuanLySanPham", action = "TaoMoiThietBi" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_sohuu_tao_moi",
    pattern: "quan-ly-san-pham/so-huu-tri-tue/tao-moi",
    defaults: new { controller = "QuanLySanPham", action = "TaoMoiSoHuuTriTue" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_tao_moi_post",
    pattern: "quan-ly-san-pham/tao-moi",
    defaults: new { controller = "QuanLySanPham", action = "TaoMoi" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_cong_nghe_chinh_sua",
    pattern: "quan-ly-san-pham/cong-nghe/chinh-sua/{id:int}",
    defaults: new { controller = "QuanLySanPham", action = "ChinhSua" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_thiet_bi_chinh_sua",
    pattern: "quan-ly-san-pham/thiet-bi/chinh-sua/{id:int}",
    defaults: new { controller = "QuanLySanPham", action = "ChinhSua" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_sohuu_chinh_sua",
    pattern: "quan-ly-san-pham/so-huu-tri-tue/chinh-sua/{id:int}",
    defaults: new { controller = "QuanLySanPham", action = "ChinhSua" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_chinh_sua_post",
    pattern: "quan-ly-san-pham/chinh-sua/{id:int}",
    defaults: new { controller = "QuanLySanPham", action = "ChinhSua" }
);
app.MapControllerRoute(
    name: "quan_ly_san_pham_xoa",
    pattern: "quan-ly-san-pham/xoa",
    defaults: new { controller = "QuanLySanPham", action = "Xoa" }
);

// ROUTE MẶC ĐỊNH

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
