using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TPApp.Areas.Cms.Controllers;
using TPApp.Configuration;
using TPApp.Data;
using TPApp.Entities;
using TPApp.Models.OpenApi;

namespace TPApp.Services.PartnerSync
{
    /// <summary>
    /// Lấy tin của sàn đối tác về SanPhamCNTB ở trạng thái chờ duyệt.
    /// Tin đã duyệt mà nội dung nguồn thay đổi thì quay lại chờ duyệt.
    /// </summary>
    public class PartnerSyncService
    {
        // Không lấy loại 4 (OCOP): Techport chưa có chỗ hiển thị.
        private static readonly int[] ProductTypes = { 1, 2, 3 };
        private const int LangId = 1;
        private const int DraftStatus = 1;
        private const int PublishedStatus = 3;
        private const int ReturnedStatus = 4;
        private const int MaxPages = 2000;
        private const int MaxRemovalChecks = 500;
        // Lấy lùi lại một chút để không sót tin ghi đúng lúc truy vấn.
        private static readonly TimeSpan Overlap = TimeSpan.FromMinutes(5);

        private readonly AppDbContext _context;
        private readonly PartnerApiClient _api;
        private readonly PartnerSyncOptions _options;
        private readonly int _mainSiteId;
        private readonly ILogger<PartnerSyncService> _logger;

        private Dictionary<string, int> _localProducts = new();
        private Dictionary<string, int> _categories = new();
        private Dictionary<string, int> _mucDo = new();

        public PartnerSyncService(AppDbContext context, PartnerApiClient api, IOptionsSnapshot<PartnerSyncOptions> options,
            IConfiguration configuration, ILogger<PartnerSyncService> logger)
        {
            _context = context;
            _api = api;
            _options = options.Value;
            _mainSiteId = int.TryParse(configuration["AppSettings:SiteId"], out var id) ? id : 1;
            _logger = logger;
        }

        public string? ConfigurationError => _options.Validate(_mainSiteId);

        /// <summary>Chạy một lần đồng bộ; kết quả hoặc lỗi được ghi vào PartnerSyncStates.</summary>
        public async Task<PartnerSyncResult> RunAsync(bool forceFull, CancellationToken ct)
        {
            if (ConfigurationError is { } error) throw new InvalidOperationException(error);

            var startedAt = DateTime.Now;
            var state = await GetStateAsync(ct);
            state.LastAttemptAt = startedAt;
            await _context.SaveChangesAsync(ct);

            try
            {
                var full = forceFull || state.LastServerTime == null || state.LastFullSyncAt == null
                    || state.LastFullSyncAt < startedAt.AddDays(-_options.FullSyncIntervalDays);
                var result = await SyncAsync(full ? null : state.LastServerTime!.Value - Overlap, startedAt, ct);

                // Chỉ ghi mốc sau khi đã lấy hết các trang; lỗi giữa chừng thì lần sau lấy lại từ mốc cũ.
                state = await GetStateAsync(ct);
                state.LastServerTime = result.ServerTime;
                state.LastSuccessAt = DateTime.Now;
                if (full) state.LastFullSyncAt = startedAt;
                state.LastMessage = result.ToString();
                await _context.SaveChangesAsync(ct);
                _logger.LogInformation("PartnerSync {Site}: {Result}", _options.SiteName, result);
                return result;
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
            {
                _context.ChangeTracker.Clear();
                state = await GetStateAsync(ct);
                var message = "Lỗi: " + ex.GetBaseException().Message;
                state.LastMessage = message.Length <= 1000 ? message : message[..1000];
                await _context.SaveChangesAsync(ct);
                throw;
            }
        }

        private async Task<PartnerSyncState> GetStateAsync(CancellationToken ct)
        {
            var state = await _context.PartnerSyncStates.FirstOrDefaultAsync(x => x.SiteId == _options.SiteId, ct);
            if (state == null)
            {
                state = new PartnerSyncState { SiteId = _options.SiteId };
                _context.PartnerSyncStates.Add(state);
            }
            return state;
        }

        private async Task<PartnerSyncResult> SyncAsync(DateTime? updatedSince, DateTime startedAt, CancellationToken ct)
        {
            await LoadLookupsAsync(ct);
            var result = new PartnerSyncResult { Full = updatedSince == null };

            foreach (var type in ProductTypes)
            {
                for (var page = 1; ; page++)
                {
                    if (page > MaxPages) throw new InvalidOperationException("API sàn đối tác trả về quá nhiều trang.");
                    var data = await _api.GetPageAsync(type, page, updatedSince, ct);
                    // serverTime của trang ĐẦU TIÊN: tin sửa trong lúc đang lấy sẽ được lấy lại lần sau.
                    result.ServerTime ??= data.ServerTime;
                    await UpsertAsync(data.Data, result, ct);
                    if (!data.HasMore || data.Data.Count == 0) break;
                }
            }

            if (result.Full) await CheckRemovedAsync(startedAt, result, ct);
            return result;
        }

        private async Task LoadLookupsAsync(CancellationToken ct)
        {
            var local = await _context.SanPhamCNTBs.AsNoTracking()
                .Where(x => x.StatusId == PublishedStatus && x.LanguageId == LangId && x.Name != null
                            && !_context.PartnerListings.Any(l => l.SanPhamId == x.ID))
                .Select(x => new { x.ID, x.Name }).ToListAsync(ct);
            _localProducts = ToLookup(local.Select(x => (x.Name, x.ID)));

            // Không dùng mã danh mục của sàn kia: quy đổi theo tên.
            var categories = await _context.Categories.AsNoTracking()
                .Where(x => x.LanguageId == LangId).OrderBy(x => x.CatId)
                .Select(x => new { x.CatId, x.Title }).ToListAsync(ct);
            _categories = ToLookup(categories.Select(x => (x.Title, x.CatId)));

            var mucDo = await _context.MucDos.AsNoTracking().Select(x => new { x.Id, x.Title }).ToListAsync(ct);
            _mucDo = ToLookup(mucDo.Select(x => (x.Title, x.Id)));
        }

        private static Dictionary<string, int> ToLookup(IEnumerable<(string? Title, int Id)> items) =>
            items.Where(x => !string.IsNullOrWhiteSpace(x.Title))
                .GroupBy(x => NormalizeName(x.Title))
                .ToDictionary(g => g.Key, g => g.First().Id);

        /// <summary>So tên không phân biệt hoa thường, dấu câu và khoảng trắng thừa.</summary>
        public static string NormalizeName(string? name) =>
            string.Join(' ', new string((name ?? "").Normalize().ToLowerInvariant()
                    .Select(c => char.IsLetterOrDigit(c) ? c : ' ').ToArray())
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));

        private async Task UpsertAsync(IReadOnlyList<TechnologyDto> rows, PartnerSyncResult result, CancellationToken ct)
        {
            // Lọc lại theo loại, phòng khi sàn nguồn bỏ qua tham số type.
            var items = rows.Where(x => ProductTypes.Contains(x.ProductType) && !string.IsNullOrWhiteSpace(x.Name))
                .GroupBy(x => x.Id).Select(g => g.Last()).ToList();
            var ids = items.Select(x => x.Id).ToList();

            // Tin cán bộ đã xóa trong CMS thì không lấy về lại.
            var deleted = await _context.PartnerDeletedListings.AsNoTracking()
                .Where(x => x.SiteId == _options.SiteId && ids.Contains(x.SourceId))
                .Select(x => x.SourceId).ToListAsync(ct);
            items.RemoveAll(x => deleted.Contains(x.Id));
            if (items.Count == 0) return;

            var existing = await _context.PartnerListings.Include(x => x.SanPham)
                .Where(x => x.SiteId == _options.SiteId && ids.Contains(x.SourceId))
                .ToDictionaryAsync(x => x.SourceId, ct);
            var changed = new List<(PartnerListing Listing, List<int> CatIds)>();
            var now = DateTime.Now;

            foreach (var dto in items)
            {
                var hash = Hash(dto);
                if (!existing.TryGetValue(dto.Id, out var listing))
                {
                    listing = new PartnerListing
                    {
                        SiteId = _options.SiteId,
                        SourceId = dto.Id,
                        FirstSyncedAt = now,
                        SanPham = new SanPhamCNTB
                        {
                            SiteId = _options.SiteId,
                            LanguageId = LangId,
                            StatusId = DraftStatus,
                            Created = now,
                            Creator = "partner-sync",
                        },
                    };
                    _context.PartnerListings.Add(listing);
                    result.Added++;
                }
                else if (listing.ContentHash != hash)
                {
                    // Nội dung đã đổi so với lúc duyệt → duyệt lại. Tin đã trả về thì giữ nguyên.
                    if (listing.SanPham.StatusId != ReturnedStatus)
                        listing.SanPham.StatusId = DraftStatus;
                    result.Updated++;
                }

                if (listing.ContentHash != hash)
                {
                    changed.Add((listing, Apply(listing, dto, now)));
                    listing.ContentHash = hash;
                }

                listing.LastSeenAt = now;
                listing.RemovedAt = null;
                listing.DuplicateOfId = _localProducts.TryGetValue(NormalizeName(dto.Name), out var dup) ? dup : null;
            }

            await using var tx = _context.Database.IsRelational()
                ? await _context.Database.BeginTransactionAsync(ct) : null;
            await _context.SaveChangesAsync(ct);

            // Bảng nối danh mục cần ID sản phẩm vừa sinh.
            var productIds = changed.Select(x => x.Listing.SanPhamId).ToList();
            _context.SanPhamCNTBCategories.RemoveRange(
                await _context.SanPhamCNTBCategories.Where(x => productIds.Contains(x.SanPhamCNTBId)).ToListAsync(ct));
            await _context.SaveChangesAsync(ct);
            _context.SanPhamCNTBCategories.AddRange(changed.SelectMany(x =>
                x.CatIds.Select(c => new SanPhamCNTBCategory { SanPhamCNTBId = x.Listing.SanPhamId, CatId = c })));
            await _context.SaveChangesAsync(ct);
            if (tx != null) await tx.CommitAsync(ct);
            _context.ChangeTracker.Clear();
        }

        /// <summary>Chép nội dung đã làm sạch vào sản phẩm; trả về danh mục đã quy đổi.</summary>
        private List<int> Apply(PartnerListing listing, TechnologyDto dto, DateTime now)
        {
            var sourceUrl = PartnerHtml.Url(dto.DetailUrl, 1000);
            var baseUrl = sourceUrl ?? _options.BaseUrl;
            string? Html(string? value) => PartnerHtml.Clean(value, baseUrl);

            var catIds = dto.Categories
                .Select(c => _categories.TryGetValue(NormalizeName(c.Title), out var id) ? id : 0)
                .Where(id => id > 0).Distinct().ToList();

            listing.SourceUrl = sourceUrl;
            listing.SourceCategories = PartnerHtml.Text(string.Join("; ", dto.Categories.Select(c => c.Title)), 1000);
            listing.OrganizationName = PartnerHtml.Text(dto.Organization?.Name, 500);
            listing.SourceUpdated = dto.Updated;

            var p = listing.SanPham;
            p.Code = $"{_options.CodePrefix}-{dto.Id:D6}";
            p.Name = PartnerHtml.Text(dto.Name, 200);
            p.QueryString = SanPhamCNTBController.ToSlug(p.Name ?? "");
            p.ProductType = dto.ProductType;
            p.CategoryId = catIds.Count == 0 ? null : string.Join(';', catIds);
            p.MoTaNgan = Html(dto.MoTaNgan);
            p.MoTa = Html(dto.MoTa);
            p.ThongSo = Html(dto.ThongSo);
            p.UuDiem = Html(dto.UuDiem);
            p.XuatXu = PartnerHtml.Text(dto.XuatXu, 200);
            p.MucDoId = _mucDo.TryGetValue(NormalizeName(dto.MucDo), out var mucDo) ? mucDo : null;
            p.TRLLevel = dto.TrlLevel;
            p.TransferMethod = PartnerHtml.Text(dto.TransferMethod, 500);
            p.DevelopmentStage = PartnerHtml.Text(dto.DevelopmentStage, 200);
            p.TargetCustomer = Html(dto.TargetCustomer);
            p.CooperationType = Html(dto.CooperationType);
            p.CooperationGoal = Html(dto.CooperationGoal);
            p.SoBang = PartnerHtml.Text(dto.SoBang, 50);
            p.NgayCapBang = dto.NgayCapBang;
            p.CoQuanChuTri = PartnerHtml.Text(dto.CoQuanChuTri, 500);
            p.ChungNhanISO = dto.ChungNhanISO;
            p.ChungNhanQuatest = dto.ChungNhanQuatest;
            p.ChungNhanKhac = !string.IsNullOrWhiteSpace(dto.ChungNhanKhac);
            p.ChungNhanKhacText = PartnerHtml.Text(dto.ChungNhanKhac, 500);
            p.QuyTrinhHinhAnh = PartnerHtml.Url(dto.ImageUrl, 500);
            p.BrochureUrl = PartnerHtml.Url(dto.BrochureUrl, 1000);
            p.Modified = now;
            p.Modifier = "partner-sync";
            return catIds;
        }

        private static string Hash(TechnologyDto dto) =>
            Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            {
                dto.Name, dto.ProductType, Categories = dto.Categories.Select(c => c.Title),
                dto.MoTaNgan, dto.MoTa, dto.ThongSo, dto.UuDiem, dto.XuatXu, dto.MucDo, dto.TrlLevel,
                dto.TransferMethod, dto.DevelopmentStage, dto.TargetCustomer, dto.CooperationType, dto.CooperationGoal,
                dto.SoBang, dto.NgayCapBang, dto.CoQuanChuTri, dto.ChungNhanISO, dto.ChungNhanQuatest, dto.ChungNhanKhac,
                dto.ImageUrl, dto.BrochureUrl, Organization = dto.Organization?.Name, dto.DetailUrl,
            })));

        /// <summary>
        /// API không báo tin đã gỡ. Tin không thấy trong lần lấy toàn bộ có thể chỉ bị sót do dồn trang,
        /// nên gọi lại từng tin: 404 mới coi là đã gỡ, còn lại thì cập nhật.
        /// </summary>
        private async Task CheckRemovedAsync(DateTime startedAt, PartnerSyncResult result, CancellationToken ct)
        {
            // DATETIME làm tròn ~3ms → trừ 1 giây để không coi nhầm tin vừa thấy là vắng.
            var threshold = startedAt.AddSeconds(-1);
            var missing = await _context.PartnerListings.AsNoTracking()
                .Where(x => x.SiteId == _options.SiteId && x.RemovedAt == null && x.LastSeenAt < threshold)
                .OrderBy(x => x.LastSeenAt).ThenBy(x => x.Id)
                .Select(x => new { x.Id, x.SourceId }).ToListAsync(ct);
            result.RemovalPending = Math.Max(0, missing.Count - MaxRemovalChecks);

            foreach (var item in missing.Take(MaxRemovalChecks))
            {
                var dto = await _api.GetByIdAsync(item.SourceId, ct);
                if (dto != null && ProductTypes.Contains(dto.ProductType))
                {
                    await UpsertAsync(new[] { dto }, result, ct);
                    continue;
                }
                var listing = await _context.PartnerListings.Include(x => x.SanPham).FirstAsync(x => x.Id == item.Id, ct);
                listing.RemovedAt = DateTime.Now;
                if (listing.SanPham.StatusId != ReturnedStatus) listing.SanPham.StatusId = DraftStatus;
                await _context.SaveChangesAsync(ct);
                result.Removed++;
            }
            _context.ChangeTracker.Clear();
        }
    }

    public class PartnerSyncResult
    {
        public bool Full { get; set; }
        public DateTime? ServerTime { get; set; }
        public int Added { get; set; }
        public int Updated { get; set; }
        public int Removed { get; set; }
        public int RemovalPending { get; set; }

        public override string ToString() =>
            $"{(Full ? "Lấy toàn bộ" : "Lấy phần thay đổi")}: {Added} tin mới, {Updated} tin cập nhật, {Removed} tin đã gỡ"
            + (RemovalPending > 0 ? $", còn {RemovalPending} tin chưa kiểm tra gỡ" : "") + ".";
    }
}
