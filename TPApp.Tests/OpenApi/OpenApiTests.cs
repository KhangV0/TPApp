using System.Text;
using Xunit;
using TPApp.Interfaces;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;

namespace TPApp.Tests.OpenApi
{
    public class OpenApiTests
    {
        // ── Mật khẩu (client_secret) ──────────────────────────────────────

        [Fact]
        public void VerifySecret_CorrectSecret_ReturnsTrue()
        {
            var secret = ApiClientService.GenerateSecret();
            var hash = ApiClientService.HashSecret(secret);

            Assert.True(ApiClientService.VerifySecret(secret, hash));
            Assert.DoesNotContain(secret, hash);
        }

        [Theory]
        [InlineData("wrong-secret")]
        [InlineData("")]
        public void VerifySecret_WrongSecret_ReturnsFalse(string attempt)
        {
            var hash = ApiClientService.HashSecret(ApiClientService.GenerateSecret());

            Assert.False(ApiClientService.VerifySecret(attempt, hash));
        }

        [Fact]
        public void VerifySecret_MalformedHash_ReturnsFalse()
        {
            Assert.False(ApiClientService.VerifySecret("abc", "plain-text-not-a-hash"));
        }

        [Fact]
        public void GenerateSecret_IsRandomLongAndBasicSafe()
        {
            var a = ApiClientService.GenerateSecret();
            var b = ApiClientService.GenerateSecret();

            Assert.NotEqual(a, b);
            Assert.True(a.Length >= 40);
            Assert.DoesNotContain(':', a);
            Assert.StartsWith("tp_", ApiClientService.GenerateClientId());
        }

        // ── HTTP Basic header ─────────────────────────────────────────────

        private static string Basic(string raw) => "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));

        [Fact]
        public void ParseBasicHeader_Valid_ReturnsCredentials()
        {
            var result = ApiBasicAuthenticationHandler.ParseBasicHeader(Basic("tp_abc:s3cr-et_X"));

            Assert.Equal(("tp_abc", "s3cr-et_X"), result);
        }

        [Fact]
        public void ParseBasicHeader_SchemeIsCaseInsensitive()
        {
            var header = "basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("tp_abc:pw"));

            Assert.Equal(("tp_abc", "pw"), ApiBasicAuthenticationHandler.ParseBasicHeader(header));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Bearer abc.def.ghi")]
        [InlineData("Basic !!!not-base64!!!")]
        public void ParseBasicHeader_InvalidHeader_ReturnsNull(string? header)
        {
            Assert.Null(ApiBasicAuthenticationHandler.ParseBasicHeader(header));
        }

        [Theory]
        [InlineData("no-colon")]
        [InlineData(":only-secret")]
        [InlineData("only-id:")]
        public void ParseBasicHeader_MissingPart_ReturnsNull(string raw)
        {
            Assert.Null(ApiBasicAuthenticationHandler.ParseBasicHeader(Basic(raw)));
        }

        // ── Client status ─────────────────────────────────────────────────

        private static ApiClientStatus Status(bool active = true, DateTime? expires = null, string[]? ips = null) =>
            new(1, "tp_x", "sha256:x", active, expires, new[] { "experts" }, ips ?? Array.Empty<string>(), 60);

        [Fact]
        public void ApiClientStatus_InactiveOrExpired_IsNotUsable()
        {
            var now = new DateTime(2026, 10, 27, 10, 0, 0);

            Assert.True(Status().IsUsable(now));
            Assert.True(Status(expires: now.AddDays(1)).IsUsable(now));
            Assert.False(Status(active: false).IsUsable(now));
            Assert.False(Status(expires: now.AddMinutes(-1)).IsUsable(now));
        }

        [Fact]
        public void ApiClientStatus_IpWhitelist()
        {
            var open = Status();
            var limited = Status(ips: new[] { "113.161.1.10" });

            Assert.True(open.IsIpAllowed("1.2.3.4"));
            Assert.True(limited.IsIpAllowed("113.161.1.10"));
            Assert.False(limited.IsIpAllowed("1.2.3.4"));
            Assert.False(limited.IsIpAllowed(null));
        }

        // ── DTO: không lộ dữ liệu cá nhân ─────────────────────────────────

        public static IEnumerable<object[]> PublicDtos => new[]
        {
            new object[] { typeof(TechnologyDto) },
            new object[] { typeof(OrganizationDto) },
            new object[] { typeof(ExpertDto) },
        };

        [Theory]
        [MemberData(nameof(PublicDtos))]
        public void PublicDtos_DoNotExposePersonalOrSensitiveFields(Type dtoType)
        {
            var forbidden = new[]
            {
                "Phone", "PhoneOther", "Email", "OwnerEmail", "Fax", "DateOfBirth", "DiaChi",
                "HoTen", "NguoiDaiDien", "MaSoThue", "YahooId", "SkypeId", "Khachhang",
                "SellPrice", "OriginalPrice", "HoSoDinhKem", "UserId", "CreatedBy", "Creator",
            };
            var props = dtoType.GetProperties().Select(p => p.Name).ToList();

            Assert.Empty(props.Intersect(forbidden, StringComparer.OrdinalIgnoreCase));
        }

        // ── Helpers ───────────────────────────────────────────────────────

        [Fact]
        public void HtmlToText_StripsTagsAndDecodesEntities()
        {
            var text = OpenDataLookupService.HtmlToText("<p>M&aacute;y <b>ozone</b></p><p>c&ocirc;ng nghiệp</p>");

            Assert.Equal("Máy ozone\ncông nghiệp", text);
            Assert.Equal("- dòng 1\n- dòng 2", OpenDataLookupService.HtmlToText("<div>- d&#242;ng 1</div><div>- dòng 2<br/></div>"));
            Assert.Null(OpenDataLookupService.HtmlToText("  "));
        }

        [Fact]
        public void ResolveIds_SkipsUnknownAndInvalidIds()
        {
            var lookup = new Dictionary<int, string?> { [12] = "Nông nghiệp", [15] = "Y tế" };

            var result = OpenDataLookupService.ResolveIds("12;abc;99;15;12", lookup);

            Assert.Equal(new[] { new LookupItem(12, "Nông nghiệp"), new LookupItem(15, "Y tế") }, result);
        }
    }
}
