using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text;
using TPApp.Configuration;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Enums;
using TPApp.Interfaces;

namespace TPApp.Controllers
{
    [Authorize]
    public class SecureController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IEmailSender _emailSender;
        private readonly ISmsSender _smsSender;
        private readonly AppDbContext _context;
        private readonly ISystemParameterService _params;
        private readonly Services.INotificationQueueService _notifQueue;
        private readonly ILogger<SecureController> _logger;

        public SecureController(IConfiguration config, IEmailSender emailSender, ISmsSender smsSender,
            AppDbContext context, ISystemParameterService @params,
            Services.INotificationQueueService notifQueue, ILogger<SecureController> logger)
        {
            _config      = config;
            _emailSender = emailSender;
            _smsSender   = smsSender;
            _context     = context;
            _params      = @params;
            _notifQueue  = notifQueue;
            _logger      = logger;
        }

        public IActionResult Index()
        {
            return Content($"Hello {User.Identity?.Name}, this is a secure area!");
        }

        /// <summary>
        /// Admin tool: encrypt a plain-text value using EncryptKeyword from appsettings.
        /// Usage: GET /Secure/Encrypt?value=yourpassword&field=SMTP_PASSWORD
        /// </summary>
        [HttpGet]
        public IActionResult Encrypt(string value = "", string field = "SMTP_PASSWORD")
        {
            if (string.IsNullOrEmpty(value))
                return Content("Usage: /Secure/Encrypt?value=yourplaintext&field=FIELD_NAME\n\nAvailable sensitive fields:\n  SMTP_PASSWORD\n  SMS_AUTH_TOKEN\n  SMS_ACCOUNT_ID");

            var encryptKeyword = _config["AppSettings:EncryptKeyword"];
            if (string.IsNullOrEmpty(encryptKeyword))
                return Content("ERROR: AppSettings:EncryptKeyword not configured in appsettings.json");

            var textBytes = System.Text.Encoding.UTF8.GetBytes(value);
            var keyBytes  = System.Text.Encoding.UTF8.GetBytes(encryptKeyword);

            for (int i = 0; i < textBytes.Length; i++)
                textBytes[i] ^= keyBytes[i % keyBytes.Length];

            var encrypted = Convert.ToBase64String(textBytes);

            return Content(
                $"Field:     {field}\n" +
                $"Encrypted: {encrypted}\n\n" +
                $"SQL:\nUPDATE SYS_PARAMETERS SET Val = '{encrypted}' WHERE Name = '{field}';\n\n" +
                $"-- Or INSERT if not exists:\n" +
                $"IF NOT EXISTS (SELECT 1 FROM SYS_PARAMETERS WHERE Name = '{field}')\n" +
                $"  INSERT INTO SYS_PARAMETERS (Name, Val, Activated, Domain) VALUES ('{field}', '{encrypted}', 1, 'techport');\n" +
                $"ELSE\n" +
                $"  UPDATE SYS_PARAMETERS SET Val = '{encrypted}' WHERE Name = '{field}';",
                "text/plain");
        }

        /// <summary>
        /// Admin tool: decrypt a Base64 encrypted value.
        /// Usage: GET /Secure/Decrypt?value=encryptedBase64
        /// </summary>
        [HttpGet]
        public IActionResult Decrypt(string value = "")
        {
            if (string.IsNullOrEmpty(value))
                return Content("Usage: /Secure/Decrypt?value=encryptedBase64");

            var encryptKeyword = _config["AppSettings:EncryptKeyword"];
            if (string.IsNullOrEmpty(encryptKeyword))
                return Content("ERROR: AppSettings:EncryptKeyword not configured.");

            try
            {
                var bytes    = Convert.FromBase64String(value);
                var keyBytes = System.Text.Encoding.UTF8.GetBytes(encryptKeyword);
                for (int i = 0; i < bytes.Length; i++)
                    bytes[i] ^= keyBytes[i % keyBytes.Length];

                return Content($"Decrypted: {System.Text.Encoding.UTF8.GetString(bytes)}", "text/plain");
            }
            catch
            {
                return Content("ERROR: Invalid Base64 or wrong EncryptKeyword.");
            }
        }

        /// <summary>
        /// Admin tool: send a test email to verify SMTP config in SYS_PARAMETERS.
        /// Usage: GET /Secure/TestEmail?to=your@email.com             (gửi trực tiếp, chờ kết quả)
        ///        GET /Secure/TestEmail?to=your@email.com&amp;queue=true  (qua NotificationWorker như mail thật)
        /// Kết quả (thành công / lỗi đầy đủ) ghi vào bảng Notifications — xem tại /Secure/EmailLog.
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "CmsAccess")]
        public async Task<IActionResult> TestEmail(string to = "", bool queue = false)
        {
            if (string.IsNullOrWhiteSpace(to))
                return Content("Usage: /Secure/TestEmail?to=recipient@email.com[&queue=true]\n\nXem log: /Secure/EmailLog", "text/plain");
            to = to.Trim();
            if (!System.Net.Mail.MailAddress.TryCreate(to, out _))
                return Content($"❌ Email không hợp lệ: {to}", "text/plain");

            var config  = await DescribeSmtpConfigAsync();
            var subject = "[TechPort] Test Email - SMTP Config OK";

            if (queue)
            {
                await _notifQueue.QueueEmailAsync(to, null, subject + " (queue)",
                    $"<p>Test email qua hàng đợi NotificationWorker.</p><p>Gửi bởi: {User.Identity?.Name} lúc {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
                return Content(
                    "⏳ Đã đưa vào hàng đợi, worker sẽ gửi trong vài giây.\n" +
                    $"Xem kết quả: /Secure/EmailLog\n\n{config}", "text/plain");
            }

            var body    = $@"
<div style='font-family:Arial,sans-serif;max-width:480px;margin:auto;border:1px solid #e0e0e0;border-radius:8px;overflow:hidden'>
  <div style='background:#1a73e8;padding:20px;text-align:center'>
    <h2 style='color:white;margin:0'>TechPort – Test Email</h2>
  </div>
  <div style='padding:24px'>
    <p>✅ SMTP configuration is working correctly.</p>
    <p><strong>Sent at:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
    <p><strong>Sent to:</strong> {to}</p>
    <p><strong>Sent by:</strong> {User.Identity?.Name}</p>
    <hr style='border:none;border-top:1px solid #e0e0e0;margin:20px 0'/>
    <p style='color:#888;font-size:12px'>This is an automated test email from TechPort admin tools.</p>
  </div>
</div>";

            // Ghi log vào Notifications để kiểm tra sau (UserId = null → không lên chuông, worker bỏ qua vì không Pending)
            var log = new Notification
            {
                Target           = to,
                Title            = subject,
                Content          = $"[TEST trực tiếp] bởi {User.Identity?.Name}",
                Channel          = (int)NotificationChannel.Email,
                CreatedDate      = DateTime.UtcNow,
                LastTriedDate    = DateTime.UtcNow,
                ProviderResponse = "TEST /Secure/TestEmail"
            };

            var sw = Stopwatch.StartNew();
            try
            {
                await _emailSender.SendAsync(to, subject, body, isHtml: true);
                sw.Stop();

                log.Status   = (int)NotificationStatus.Success;
                log.SentDate = DateTime.UtcNow;
                await SaveLogAsync(log);

                return Content(
                    $"✅ Test email sent successfully to: {to}\nTime: {DateTime.Now:HH:mm:ss} ({sw.Elapsed.TotalSeconds:0.0}s)\n" +
                    $"Log #{log.Id}\n\n{config}", "text/plain");
            }
            catch (Exception ex)
            {
                sw.Stop();
                var detail = ExceptionChain(ex);
                _logger.LogError(ex, "[TestEmail] Failed to send to {To}", to);

                log.Status     = (int)NotificationStatus.Failed;
                log.RetryCount = 1;
                log.LastError  = detail.Length > 1000 ? detail[..1000] : detail;
                await SaveLogAsync(log);

                return Content(
                    $"❌ Failed to send email to: {to} ({sw.Elapsed.TotalSeconds:0.0}s)\nLog #{log.Id}\n\n" +
                    $"Error:\n{detail}\n\n{config}\n\n" +
                    "Check SYS_PARAMETERS: SMTP_HOST, SMTP_PORT, SMTP_EMAIL, SMTP_PASSWORD", "text/plain");
            }
        }

        /// <summary>
        /// Admin tool: xem log gửi email (mail thông báo thật + mail test) từ bảng Notifications.
        /// Usage: GET /Secure/EmailLog?take=50&amp;onlyErrors=true
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "CmsAccess")]
        public async Task<IActionResult> EmailLog(int take = 50, bool onlyErrors = false)
        {
            take = Math.Clamp(take, 1, 500);
            var query = _context.Notifications.AsNoTracking()
                .Where(n => n.Channel == (int)NotificationChannel.Email);
            if (onlyErrors)
                query = query.Where(n => n.Status == (int)NotificationStatus.Failed || n.LastError != null);

            var rows = await query.OrderByDescending(n => n.Id).Take(take).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine(await DescribeSmtpConfigAsync());
            sb.AppendLine();
            sb.AppendLine($"{rows.Count} email gần nhất{(onlyErrors ? " (chỉ lỗi)" : "")} — giờ VN (UTC+7)");
            sb.AppendLine(new string('-', 100));
            foreach (var n in rows)
            {
                var status = (NotificationStatus)n.Status switch
                {
                    NotificationStatus.Success => "✅ OK  ",
                    NotificationStatus.Failed  => "❌ LỖI ",
                    _                          => "⏳ CHỜ "
                };
                sb.AppendLine($"#{n.Id} {status} {n.CreatedDate.AddHours(7):dd/MM HH:mm:ss}  → {n.Target}  (thử {n.RetryCount} lần)");
                sb.AppendLine($"    {n.Title}");
                if (!string.IsNullOrEmpty(n.LastError))
                    sb.AppendLine($"    Lỗi: {n.LastError}");
            }
            return Content(sb.ToString(), "text/plain; charset=utf-8");
        }

        private async Task SaveLogAsync(Notification log)
        {
            try
            {
                _context.Notifications.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[TestEmail] Could not write log row");
            }
        }

        /// <summary>Cấu hình SMTP đang dùng (không hiện mật khẩu).</summary>
        private async Task<string> DescribeSmtpConfigAsync()
        {
            var host    = await _params.GetAsync(ParameterKeys.SmtpHost) ?? "(trống → smtp.gmail.com)";
            var port    = await _params.GetIntAsync(ParameterKeys.SmtpPort, 587);
            var email   = await _params.GetAsync(ParameterKeys.SmtpEmail) ?? "(trống)";
            var hasPass = !string.IsNullOrEmpty(await _params.GetAsync(ParameterKeys.SmtpPassword));
            var enabled = await _params.GetBoolAsync(ParameterKeys.NotificationEnableEmail, true);
            return $"SMTP: {host}:{port} (STARTTLS) | Tài khoản: {email} | Mật khẩu: {(hasPass ? "đã có" : "TRỐNG")}\n" +
                   $"NOTIFICATION_ENABLE_EMAIL: {(enabled ? "bật" : "TẮT — worker không gửi mail thông báo thật")}";
        }

        /// <summary>Gộp message của exception và mọi inner exception (lỗi gốc SMTP thường nằm bên trong).</summary>
        private static string ExceptionChain(Exception ex)
        {
            var sb = new StringBuilder();
            for (var e = ex; e != null; e = e.InnerException)
                sb.AppendLine($"- {e.GetType().Name}: {e.Message}");
            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Admin tool: send a test SMS to verify SMS config in SYS_PARAMETERS.
        /// Usage: GET /Secure/TestSms?to=+84xxxxxxxxx
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> TestSms(string to = "")
        {
            if (string.IsNullOrEmpty(to))
                return Content("Usage: /Secure/TestSms?to=+84xxxxxxxxx\n\nPhone number must include country code (e.g. +84912345678)");

            try
            {
                await _smsSender.SendAsync(to, $"[TechPort] Test SMS - Config OK. Sent at {DateTime.Now:HH:mm:ss}");
                return Content($"✅ Test SMS sent successfully to: {to}\nTime: {DateTime.Now:HH:mm:ss}", "text/plain");
            }
            catch (Exception ex)
            {
                return Content($"❌ Failed to send SMS to: {to}\n\nError: {ex.Message}\n\nCheck SYS_PARAMETERS: SMS_ACCOUNT_ID, SMS_AUTH_TOKEN, SMS_FROM_NUMBER", "text/plain");
            }
        }
    }
}
