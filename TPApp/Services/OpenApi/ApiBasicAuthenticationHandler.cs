using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using TPApp.Interfaces;

namespace TPApp.Services.OpenApi
{
    /// <summary>
    /// Xác thực Open Data API bằng HTTP Basic: mỗi request gửi
    /// <c>Authorization: Basic base64(client_id:client_secret)</c> (tên đăng nhập / mật khẩu cấp trong CMS).
    /// Bắt buộc chạy trên HTTPS.
    /// </summary>
    public class ApiBasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private const string FailureItemKey = "OpenApi.AuthFailure";
        private const string Realm = "Techport Open Data API";

        private readonly IApiClientService _clients;

        public ApiBasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IApiClientService clients)
            : base(options, logger, encoder)
        {
            _clients = clients;
        }

        /// <summary>"Basic dHBfeHg6c2VjcmV0" → ("tp_xx", "secret"). NULL nếu header sai định dạng.</summary>
        public static (string ClientId, string Secret)? ParseBasicHeader(string? header)
        {
            if (string.IsNullOrWhiteSpace(header) || !AuthenticationHeaderValue.TryParse(header, out var value))
                return null;
            if (!"Basic".Equals(value.Scheme, StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(value.Parameter))
                return null;

            string decoded;
            try
            {
                decoded = Encoding.UTF8.GetString(Convert.FromBase64String(value.Parameter));
            }
            catch (FormatException)
            {
                return null;
            }

            var sep = decoded.IndexOf(':');
            if (sep <= 0 || sep == decoded.Length - 1) return null;
            return (decoded[..sep].Trim(), decoded[(sep + 1)..].Trim());
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return AuthenticateResult.NoResult();

            var creds = ParseBasicHeader(Request.Headers.Authorization);
            if (creds == null)
                return Fail("Header Authorization không đúng định dạng Basic base64(client_id:client_secret).");

            var ip = Context.Connection.RemoteIpAddress?.ToString();
            var (client, error) = await _clients.AuthenticateAsync(creds.Value.ClientId, creds.Value.Secret, ip);
            if (client == null)
            {
                Logger.LogWarning("Open API auth rejected: {ClientId} from {Ip}: {Error}", creds.Value.ClientId, ip, error);
                return Fail(error switch
                {
                    ApiCredentialError.Inactive => "Tài khoản đã bị khóa.",
                    ApiCredentialError.Expired => "Tài khoản đã hết hạn.",
                    ApiCredentialError.IpNotAllowed => "IP không nằm trong danh sách được phép.",
                    _ => "Sai tên đăng nhập (client_id) hoặc mật khẩu (client_secret).",
                });
            }

            OpenApiSetup.SetCurrentClient(Context, client);

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(OpenApiConstants.ClaimClientId, client.ClientId),
                new Claim(OpenApiConstants.ClaimScope, string.Join(' ', client.Scopes)),
            }, Scheme.Name);
            return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name));
        }

        private AuthenticateResult Fail(string message)
        {
            Context.Items[FailureItemKey] = message;
            return AuthenticateResult.Fail(message);
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.Headers.WWWAuthenticate = $"Basic realm=\"{Realm}\", charset=\"UTF-8\"";
            var detail = Context.Items[FailureItemKey] as string
                         ?? "Thiếu thông tin đăng nhập. Gửi header Authorization: Basic base64(client_id:client_secret).";
            return OpenApiSetup.WriteProblemAsync(Context, StatusCodes.Status401Unauthorized, "Unauthorized", detail);
        }

        protected override Task HandleForbiddenAsync(AuthenticationProperties properties) =>
            OpenApiSetup.WriteProblemAsync(Context, StatusCodes.Status403Forbidden,
                "Forbidden", "Tài khoản không được cấp quyền cho nhóm dữ liệu này.");
    }
}
