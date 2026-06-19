using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TPApp.Entities;
using TPApp.Helpers;
using TPApp.ViewModel;
using TPApp.Interfaces;

namespace TPApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAccountService _accountService;
        private readonly IVerificationService _verify;
        private readonly string _domainName;
        private readonly int _siteId;
        private readonly int _languageId;

        public AccountController(
            UserManager<ApplicationUser> userManager, 
            SignInManager<ApplicationUser> signInManager,
            IAccountService accountService,
            IVerificationService verify,
            IOptions<AppSettings> appSettings,
            IConfiguration config)
        {
            _userManager    = userManager;
            _signInManager  = signInManager;
            _accountService = accountService;
            _verify         = verify;

            // Lấy domain từ AppSettings, fallback về techport.vn
            var raw = appSettings?.Value?.MainDomain ?? string.Empty;
            _domainName = string.IsNullOrWhiteSpace(raw) ? "techport.vn" : new Uri(raw).Host;

            _siteId = int.TryParse(config["AppSettings:SiteId"], out var sId) ? sId : 1;
            _languageId = int.TryParse(config["AppSettings:LanguageId"], out var lId) ? lId : 1;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /dang-ky.html
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, [FromServices] TPApp.Data.AppDbContext context)
        {
            if (ModelState.IsValid)
            {
                // Manual check because Normalized columns are ignored
                if (context.Users.Any(u => u.UserName == model.UserName))
                {
                     ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại.");
                     return View(model);
                }
                // Check Email if needed. IdentityUser allows duplicate emails by default if configured so, 
                // but usually we want unique. Note: NormalizedEmail is ignored so checking Email directly.
                if (context.Users.Any(u => u.Email == model.Email))
                {
                     ModelState.AddModelError("Email", "Email đã tồn tại.");
                     return View(model);
                }

                var user = new ApplicationUser
                {
                    UserName = model.UserName, 
                    Email = model.Email,
                    FullName = model.FullName,
                    Created = DateTime.Now,
                    IsActivated = true,
                    Domain = _domainName,
                    LanguageId = _languageId,
                    SiteId = _siteId,
                    ParentId = 0,
                    // PhoneNumber maps to Mobile column automatically
                    PhoneNumber = model.PhoneNumber 
                };

                // Manual Password Hashing
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

                // Add to Context directly to bypass Identity Validators that might rely on Normalized columns
                context.Users.Add(user);
                await context.SaveChangesAsync();
                
                // Sign In
                await _signInManager.SignInAsync(user, isPersistent: false);
                    
                // Set Session for legacy support
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.UserName);

                return RedirectToAction("Index", "Dashboard");
            }
            return View(model);
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /dang-nhap.html
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, [FromServices] TPApp.Data.AppDbContext context, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // Manual lookup because Normalized columns are ignored
                var user = context.Users.FirstOrDefault(u => u.UserName == model.UserName);
                
                if (user != null)
                {
                    // Verify password
                    var passwordVerification = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
                    if (passwordVerification == PasswordVerificationResult.Success)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: model.RememberMe);

                        user.LastLogin = DateTime.Now;
                        await context.SaveChangesAsync();

                        // Set Session for legacy support
                        HttpContext.Session.SetInt32("UserId", user.Id);
                        HttpContext.Session.SetString("Username", user.UserName);

                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Dashboard");
                    }
                }
                
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác.");
            }
            return View(model);
        }

        // POST: /Account/LoginAjax - AJAX Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAjax(LoginViewModel model, [FromServices] TPApp.Data.AppDbContext context, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { success = false, errors });
            }

            // Manual lookup because Normalized columns are ignored
            var user = context.Users.FirstOrDefault(u => u.UserName == model.UserName);
            
            if (user != null)
            {
                // Verify password
                var passwordVerification = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
                if (passwordVerification == PasswordVerificationResult.Success)
                {
                    await _signInManager.SignInAsync(user, isPersistent: model.RememberMe);

                    user.LastLogin = DateTime.Now;
                    await context.SaveChangesAsync();

                    // Set Session for legacy support
                    HttpContext.Session.SetInt32("UserId", user.Id);
                    HttpContext.Session.SetString("Username", user.UserName);

                    var redirectUrl = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) 
                        ? returnUrl 
                        : Url.Action("Index", "Dashboard");

                    return Json(new { success = true, redirectUrl });
                }
            }
            
            return Json(new { success = false, errors = new[] { "Tên đăng nhập hoặc mật khẩu không chính xác." } });
        }

        // POST: /Account/RegisterAjax - AJAX Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterAjax(RegisterViewModel model, [FromServices] TPApp.Data.AppDbContext context)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { success = false, errors });
            }

            // Case-insensitive duplicate checks
            var userNameLower = model.UserName.Trim().ToLower();
            var emailLower = model.Email.Trim().ToLower();

            if (context.Users.Any(u => u.UserName.ToLower() == userNameLower))
            {
                return Json(new { success = false, errors = new[] { "Tên đăng nhập đã tồn tại." } });
            }

            if (context.Users.Any(u => u.Email.ToLower() == emailLower))
            {
                return Json(new { success = false, errors = new[] { "Email đã được sử dụng." } });
            }

            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.UserName.Trim(),
                    Email = model.Email.Trim(),
                    FullName = model.FullName,
                    Created = DateTime.Now,
                    IsActivated = true,
                    Domain = _domainName,
                    LanguageId = _languageId,
                    SiteId = _siteId,
                    ParentId = 0,
                    PhoneNumber = model.PhoneNumber
                };

                // Manual Password Hashing
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

                // Add to Context directly
                context.Users.Add(user);
                await context.SaveChangesAsync();

                // Sign In
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Set Session for legacy support
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.UserName);

                var redirectUrl = Url.Action("Index", "Dashboard");
                return Json(new { success = true, redirectUrl });
            }
            catch (Exception)
            {
                return Json(new { success = false, errors = new[] { "Không thể tạo tài khoản. Vui lòng thử lại sau." } });
            }
        }


        // GET: /Account/Profile
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            var model = await _accountService.GetProfileAsync(userId);
            
            if (model == null)
                return NotFound();
            
            return View(model);
        }

        // POST: /Account/Profile
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileVm model, IFormFile? avatar)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = int.Parse(_userManager.GetUserId(User)!);

            try
            {
                // Upload avatar if provided
                if (avatar != null)
                {
                    var avatarPath = await _accountService.UploadAvatarAsync(userId, avatar);
                    model.AvatarUrl = avatarPath;
                }

                // Update profile
                var success = await _accountService.UpdateProfileAsync(userId, model);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Profile));
                }
                
                ModelState.AddModelError("", "Không thể cập nhật thông tin");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }

        // GET: /Account/ChangePassword
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: /Account/ChangePassword
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = int.Parse(_userManager.GetUserId(User)!);

            try
            {
                var success = await _accountService.ChangePasswordAsync(userId, model);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                    return RedirectToAction(nameof(Profile));
                }
                
                ModelState.AddModelError("", "Không thể đổi mật khẩu");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear(); // Clear legacy session
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ─── POST /Account/UpdatePhone (AJAX) ──────────────────────────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdatePhone([FromBody] UpdatePhoneDto dto)
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            if (string.IsNullOrWhiteSpace(dto.Phone))
                return Json(new { success = false, message = "Số điện thoại không hợp lệ." });
            var ok = await _verify.UpdatePhoneAsync(userId, dto.Phone.Trim());
            return Json(new { success = ok, message = ok ? "✅ Đã cập nhật SĐT." : "Lỗi cập nhật." });
        }

        // ─── POST /Account/SendEmailOtp (AJAX) ─────────────────────────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendEmailOtp()
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            var ok = await _verify.SendEmailOtpAsync(userId);
            return Json(new { success = ok, message = ok ? "📧 Mã OTP đã được gửi đến email của bạn." : "Không thể gửi OTP. Kiểm tra lại email." });
        }

        // ─── POST /Account/SendPhoneOtp (AJAX) ─────────────────────────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendPhoneOtp()
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            var ok = await _verify.SendPhoneOtpAsync(userId);
            return Json(new { success = ok, message = ok ? "📱 Mã OTP đã được gửi đến số điện thoại." : "Không thể gửi OTP. Kiểm tra lại SĐT." });
        }

        // ─── POST /Account/VerifyEmailOtp (AJAX) ───────────────────────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> VerifyEmailOtp([FromBody] OtpDto dto)
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            var (ok, msg) = await _verify.VerifyEmailOtpAsync(userId, dto.Otp);
            return Json(new { success = ok, message = msg });
        }

        // ─── POST /Account/VerifyPhoneOtp (AJAX) ───────────────────────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> VerifyPhoneOtp([FromBody] OtpDto dto)
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            var (ok, msg) = await _verify.VerifyPhoneOtpAsync(userId, dto.Otp);
            return Json(new { success = ok, message = msg });
        }

        // ─── POST /Account/UploadDoc (form) ─────────────────────────────────────
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDoc(int docType, IFormFile? docFile,
            [FromServices] IWebHostEnvironment env)
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            if (docFile == null)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn file.";
                return RedirectToAction(nameof(Profile));
            }
            var (ok, msg) = await _verify.UploadDocAsync(userId, docType, docFile, env);
            if (ok) TempData["SuccessMessage"] = msg;
            else    TempData["ErrorMessage"]   = msg;
            return RedirectToAction(nameof(Profile));
        }

        // ─── POST /Account/UploadDocAjax (AJAX – used from Step 6) ──────────────
        [Authorize, HttpPost, IgnoreAntiforgeryToken]
        public async Task<IActionResult> UploadDocAjax(int docType, IFormFile? docFile,
            [FromServices] IWebHostEnvironment env)
        {
            var userId = int.Parse(_userManager.GetUserId(User)!);
            if (docFile == null)
                return Json(new { success = false, message = "Vui lòng chọn file." });
            var (ok, msg) = await _verify.UploadDocAsync(userId, docType, docFile, env);
            return Json(new { success = ok, message = msg });
        }
    }
}

// ─── DTOs (file-level, outside namespace scope) ──────────────────────────────
public record UpdatePhoneDto(string Phone);
public record OtpDto(string Otp);
