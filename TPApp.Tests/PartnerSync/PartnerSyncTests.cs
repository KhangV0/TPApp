using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using TPApp.BackgroundServices;
using TPApp.Configuration;
using TPApp.Controllers.OpenApi;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Models.OpenApi;
using TPApp.Services.OpenApi;
using TPApp.Services.PartnerSync;
using Xunit;

namespace TPApp.Tests.PartnerSync
{
    public class PartnerSyncTests
    {
        private const int PartnerSite = 15;
        private readonly string _dbName = Guid.NewGuid().ToString();
        private readonly FakePartnerApi _api = new();

        private AppDbContext Db() => new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(_dbName).Options);

        private async Task<PartnerSyncResult> RunAsync(bool full = false)
        {
            var options = Mock.Of<IOptionsSnapshot<PartnerSyncOptions>>(o => o.Value == new PartnerSyncOptions
            {
                SiteId = PartnerSite, ClientId = "ct_test", ClientSecret = "x", RequestsPerMinute = 1_000_000,
            });
            var http = new Mock<IHttpClientFactory>();
            http.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(_api, disposeHandler: false));
            await using var db = Db();
            return await new PartnerSyncService(db, new PartnerApiClient(http.Object, options), options,
                new ConfigurationBuilder().Build(), NullLogger<PartnerSyncService>.Instance).RunAsync(full, default);
        }

        private static TechnologyDto Dto(int id, string name, int type = 1) => new()
        {
            Id = id, Name = name, ProductType = type, DetailUrl = $"https://mekongx.vn/p-{id}.html",
            Updated = new DateTime(2026, 12, 1),
        };

        private async Task<PartnerListing> ListingAsync(int sourceId)
        {
            await using var db = Db();
            return await db.PartnerListings.Include(x => x.SanPham).SingleAsync(x => x.SourceId == sourceId);
        }

        private async Task SetStatusAsync(int sourceId, int statusId)
        {
            await using var db = Db();
            (await db.PartnerListings.Include(x => x.SanPham).SingleAsync(x => x.SourceId == sourceId)).SanPham.StatusId = statusId;
            await db.SaveChangesAsync();
        }

        [Fact]
        public async Task NewListing_IsDraftUnderPartnerSite_AndMapsCategoryByTitle()
        {
            await using (var db = Db())
            {
                db.Categories.Add(new Category { CatId = 7, Title = "Cơ khí", LanguageId = 1 });
                await db.SaveChangesAsync();
            }
            var dto = Dto(123, "Máy sấy");
            dto.Categories = new[] { new LookupItem(999, "cơ  khí"), new LookupItem(7, "Không có") };
            _api.Items.Add(dto);

            var result = await RunAsync();

            var x = await ListingAsync(123);
            Assert.Equal(1, result.Added);
            Assert.Equal(1, x.SanPham.StatusId);
            Assert.Equal(PartnerSite, x.SanPham.SiteId);
            Assert.Equal("CT-000123", x.SanPham.Code);
            Assert.Equal("7", x.SanPham.CategoryId);
            await using var check = Db();
            Assert.Equal(7, (await check.SanPhamCNTBCategories.SingleAsync()).CatId);
        }

        [Fact]
        public async Task SameSourceIdAsLocalProduct_DoesNotTouchLocalProduct()
        {
            await using (var db = Db())
            {
                db.SanPhamCNTBs.Add(new SanPhamCNTB { ID = 5, Name = "Tin của Techport", StatusId = 3, LanguageId = 1, SiteId = 1 });
                await db.SaveChangesAsync();
            }
            _api.Items.Add(Dto(5, "Tin khác hẳn"));

            await RunAsync();

            await using var check = Db();
            Assert.Equal("Tin của Techport", (await check.SanPhamCNTBs.SingleAsync(x => x.ID == 5)).Name);
            Assert.Null((await ListingAsync(5)).DuplicateOfId);
        }

        [Fact]
        public async Task SameName_IsFlaggedAsDuplicate()
        {
            await using (var db = Db())
            {
                db.SanPhamCNTBs.Add(new SanPhamCNTB { ID = 5, Name = "Máy sấy  lúa", StatusId = 3, LanguageId = 1, SiteId = 1 });
                await db.SaveChangesAsync();
            }
            _api.Items.Add(Dto(900, "MÁY SẤY LÚA."));

            await RunAsync();

            Assert.Equal(5, (await ListingAsync(900)).DuplicateOfId);
        }

        [Fact]
        public async Task Html_IsSanitized_AndOcopIgnored()
        {
            var dto = Dto(1, "Máy <b>A</b>");
            dto.MoTa = "<p onclick=\"x()\">Tốt</p><script>alert(1)</script><img src=\"/a.png\" onerror=\"x()\"><form><input></form>";
            dto.MoTaNgan = "<a href=\"javascript:alert(1)\">x</a>";
            dto.ImageUrl = "javascript:alert(1)";
            _api.Items.Add(dto);
            _api.Items.Add(Dto(2, "OCOP", type: 4));
            _api.IgnoreType = true;

            await RunAsync();

            var p = (await ListingAsync(1)).SanPham;
            Assert.Contains("Tốt", p.MoTa);
            Assert.Contains("https://mekongx.vn/a.png", p.MoTa);
            foreach (var bad in new[] { "script", "onclick", "onerror", "<form", "<input" })
                Assert.DoesNotContain(bad, p.MoTa);
            Assert.DoesNotContain("javascript", p.MoTaNgan);
            Assert.Null(p.QuyTrinhHinhAnh);
            await using var db = Db();
            Assert.Equal(1, await db.PartnerListings.CountAsync());
        }

        [Theory]
        [InlineData(3, 1)] // đang xuất bản → chờ duyệt lại
        [InlineData(4, 4)] // đã trả về → giữ nguyên
        public async Task ChangedContent_ResetsPublishedOnly(int before, int after)
        {
            _api.Items.Add(Dto(1, "Máy A"));
            await RunAsync();
            await SetStatusAsync(1, before);

            await RunAsync();
            Assert.Equal(before, (await ListingAsync(1)).SanPham.StatusId); // nội dung không đổi → giữ trạng thái

            _api.Items[0].MoTa = "<p>mới</p>";
            var result = await RunAsync();

            Assert.Equal(1, result.Updated);
            Assert.Equal(after, (await ListingAsync(1)).SanPham.StatusId);
        }

        [Fact]
        public async Task SecondRun_IsIncremental_FromFirstPageServerTime()
        {
            for (var i = 1; i <= 150; i++) _api.Items.Add(Dto(i, $"Máy {i}"));
            var first = await RunAsync();
            Assert.True(first.Full);
            Assert.Equal(150, first.Added);

            _api.Requests.Clear();
            var second = await RunAsync();

            Assert.False(second.Full);
            // serverTime tăng 1 phút mỗi lượt gọi; mốc phải là của trang đầu, trừ 5 phút dự phòng.
            var expected = Uri.EscapeDataString("2026-12-28T01:55:00");
            Assert.Contains(_api.Requests, r => r.Contains("updatedSince=" + expected) || r.Contains("updatedSince=2026-12-28T01:55:00"));
        }

        [Fact]
        public async Task FailureMidway_KeepsWatermark_AndRecordsMessage()
        {
            _api.FailOnType = 2;
            _api.Items.Add(Dto(1, "Máy A"));

            await Assert.ThrowsAsync<HttpRequestException>(() => RunAsync());

            await using var db = Db();
            var state = await db.PartnerSyncStates.SingleAsync();
            Assert.Null(state.LastServerTime);
            Assert.Null(state.LastSuccessAt);
            Assert.NotNull(state.LastAttemptAt);
            Assert.StartsWith("Lỗi", state.LastMessage);
        }

        [Fact]
        public async Task FullRun_HidesOnly404_AndKeepsListingMissedByPaging()
        {
            _api.Items.Add(Dto(1, "Đã gỡ"));
            _api.Items.Add(Dto(2, "Bị sót do dồn trang"));
            await RunAsync();
            await SetStatusAsync(1, 3);
            await SetStatusAsync(2, 3);
            await using (var db = Db())
            {
                foreach (var l in db.PartnerListings) l.LastSeenAt = DateTime.Now.AddDays(-7);
                await db.SaveChangesAsync();
            }

            _api.Items.RemoveAt(0);
            _api.OmitFromList.Add(2);
            var result = await RunAsync(full: true);

            Assert.Equal(1, result.Removed);
            var gone = await ListingAsync(1);
            Assert.NotNull(gone.RemovedAt);
            Assert.Equal(1, gone.SanPham.StatusId);
            var kept = await ListingAsync(2);
            Assert.Null(kept.RemovedAt);
            Assert.Equal(3, kept.SanPham.StatusId);
        }

        [Fact]
        public async Task OpenApi_DoesNotReshareApprovedPartnerListings()
        {
            await using (var db = Db())
            {
                db.SanPhamCNTBs.Add(new SanPhamCNTB { ID = 5, Name = "Tin của Techport", StatusId = 3, LanguageId = 1, SiteId = 1 });
                await db.SaveChangesAsync();
            }
            _api.Items.Add(Dto(900, "Tin Cần Thơ"));
            await RunAsync();
            await SetStatusAsync(900, 3);

            await using var check = Db();
            var lookup = new OpenDataLookupService(check, new MemoryCache(new MemoryCacheOptions()), new ConfigurationBuilder().Build());
            var controller = new OpenApiTechnologiesController(check, lookup)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext
                    {
                        RequestServices = new ServiceCollection().AddOptions().BuildServiceProvider(),
                    },
                },
            };
            var result = (await controller.List(null, null, null, null)).Value!;

            Assert.Equal("Tin của Techport", Assert.Single(result.Data).Name);
        }

        [Fact]
        public async Task DeletedListing_IsNotFetchedAgain()
        {
            await using (var db = Db())
            {
                db.PartnerDeletedListings.Add(new PartnerDeletedListing { SiteId = PartnerSite, SourceId = 1, DeletedAt = DateTime.Now });
                await db.SaveChangesAsync();
            }
            _api.Items.Add(Dto(1, "Đã xóa"));
            _api.Items.Add(Dto(2, "Còn lại"));

            Assert.Equal(1, (await RunAsync(full: true)).Added);

            await using var check = Db();
            Assert.Equal(2, (await check.PartnerListings.SingleAsync()).SourceId);
        }

        [Fact]
        public async Task SystemParameters_OverrideAppSettings_IgnoringEmptyInvalidAndInactive()
        {
            await using var db = Db();
            void Add(string name, string val, bool active = true) =>
                db.SystemParameters.Add(new SystemParameter { Name = "PARTNER_CT_" + name, Val = val, Activated = active, Domain = "techport" });
            Add("API_BASE", "https://b.test/api/v1");
            Add("CLIENT_ID", "cms");
            Add("SECRET", "");
            Add("ENABLED", "1");
            Add("DAILY_HOUR", "99");
            Add("FULL_SYNC_DAYS", "3");
            Add("REQUESTS_PER_MINUTE", "10", active: false);
            await db.SaveChangesAsync();

            var options = new PartnerSyncOptions { ClientId = "file", ClientSecret = "x" };
            new PartnerSyncOptionsSetup(db).Configure(options);

            Assert.Equal(("https://b.test/api/v1", "cms", "x", true), (options.BaseUrl, options.ClientId, options.ClientSecret, options.Enabled));
            Assert.Equal((2, 3, 50), (options.DailyHour, options.FullSyncIntervalDays, options.RequestsPerMinute));
        }

        [Theory]
        [InlineData("PARTNER_CT_SECRET", "abc", PartnerParameters.Mask)]
        [InlineData("PARTNER_CT_SECRET", "", "")]
        [InlineData("PARTNER_CT_CLIENT_ID", "abc", "abc")]
        [InlineData("SMTP_HOST", "abc", "abc")]
        public void PartnerSecret_IsMasked(string name, string val, string shown) =>
            Assert.Equal(shown, PartnerParameters.Display(name, val));

        [Fact]
        public async Task TooManyRequests_IsRetried()
        {
            _api.TooManyRequestsOnce = true;
            _api.Items.Add(Dto(1, "Máy A"));
            Assert.Equal(1, (await RunAsync()).Added);
        }

        [Theory]
        [InlineData("https://mekongx.vn/api/v1", 15, true)]
        [InlineData("http://localhost:7000/api/v1", 15, true)]
        [InlineData("http://mekongx.vn/api/v1", 15, false)]
        [InlineData("https://mekongx.vn/api/v1", 1, false)]
        public void Options_RequireHttps_AndSeparateSite(string baseUrl, int siteId, bool valid) =>
            Assert.Equal(valid, new PartnerSyncOptions { BaseUrl = baseUrl, SiteId = siteId, ClientId = "a", ClientSecret = "b" }
                .Validate(mainSiteId: 1) == null);

        [Fact]
        public void IsDue_OncePerDay_WithRetryAfterAnHour()
        {
            var now = new DateTime(2026, 12, 28, 3, 0, 0);
            Assert.True(PartnerSyncWorker.IsDue(now, 2, null, null));
            Assert.False(PartnerSyncWorker.IsDue(now.Date.AddHours(1), 2, null, null));
            Assert.False(PartnerSyncWorker.IsDue(now, 2, now.AddMinutes(-30), now.AddMinutes(-40)));
            Assert.False(PartnerSyncWorker.IsDue(now, 2, now.AddDays(-1), now.AddMinutes(-30)));
            Assert.True(PartnerSyncWorker.IsDue(now, 2, now.AddDays(-1), now.AddMinutes(-61)));
        }

        private class FakePartnerApi : HttpMessageHandler
        {
            public List<TechnologyDto> Items { get; } = new();
            public HashSet<int> OmitFromList { get; } = new();
            public List<string> Requests { get; } = new();
            public bool IgnoreType { get; set; }
            public int? FailOnType { get; set; }
            public bool TooManyRequestsOnce { get; set; }
            private DateTime _serverTime = new(2026, 12, 28, 1, 59, 0);

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                Requests.Add(request.RequestUri!.ToString());
                Assert.Equal("Basic", request.Headers.Authorization?.Scheme);
                if (TooManyRequestsOnce)
                {
                    TooManyRequestsOnce = false;
                    var busy = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
                    busy.Headers.Add("Retry-After", "0");
                    return Task.FromResult(busy);
                }

                var path = request.RequestUri.AbsolutePath;
                if (!path.EndsWith("/technologies"))
                {
                    var item = Items.FirstOrDefault(x => x.Id == int.Parse(path.Split('/').Last()));
                    return Task.FromResult(item == null ? new HttpResponseMessage(HttpStatusCode.NotFound) : Json(item));
                }

                var q = System.Web.HttpUtility.ParseQueryString(request.RequestUri.Query);
                int type = int.Parse(q["type"]!), page = int.Parse(q["page"]!), size = int.Parse(q["pageSize"]!);
                if (type == FailOnType) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden));
                _serverTime = _serverTime.AddMinutes(1);
                var rows = Items.Where(x => (IgnoreType || x.ProductType == type) && !OmitFromList.Contains(x.Id)).ToList();
                return Task.FromResult(Json(new PagedResult<TechnologyDto>
                {
                    Data = rows.Skip((page - 1) * size).Take(size).ToList(),
                    Page = page, PageSize = size, Total = rows.Count, HasMore = page * size < rows.Count, ServerTime = _serverTime,
                }));
            }

            private static HttpResponseMessage Json(object value) => new(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(value, new JsonSerializerOptions(JsonSerializerDefaults.Web)),
                    Encoding.UTF8, "application/json"),
            };
        }
    }
}
