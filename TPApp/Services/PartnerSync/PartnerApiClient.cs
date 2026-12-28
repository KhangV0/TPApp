using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;
using TPApp.Configuration;
using TPApp.Models.OpenApi;

namespace TPApp.Services.PartnerSync
{
    /// <summary>Gọi API chia sẻ của sàn đối tác (cùng định dạng với /api/v1 của Techport).</summary>
    public class PartnerApiClient
    {
        public const string HttpClientName = "PartnerSync";
        public const int PageSize = 100;
        private const int MaxAttempts = 4;
        private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromMinutes(2);

        private readonly IHttpClientFactory _httpFactory;
        private readonly PartnerSyncOptions _options;
        private DateTime _nextRequestAt = DateTime.MinValue;

        public PartnerApiClient(IHttpClientFactory httpFactory, IOptionsSnapshot<PartnerSyncOptions> options)
        {
            _httpFactory = httpFactory;
            _options = options.Value;
        }

        public async Task<PagedResult<TechnologyDto>> GetPageAsync(int type, int page, DateTime? updatedSince, CancellationToken ct)
        {
            var url = $"technologies?type={type}&page={page}&pageSize={PageSize}";
            if (updatedSince.HasValue)
                url += "&updatedSince=" + updatedSince.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            return await GetAsync<PagedResult<TechnologyDto>>(url, ct)
                ?? throw new HttpRequestException("API sàn đối tác trả về 404. Kiểm tra PartnerSync:BaseUrl.");
        }

        /// <summary>null = sàn nguồn trả 404 (tin đã gỡ).</summary>
        public Task<TechnologyDto?> GetByIdAsync(int id, CancellationToken ct) =>
            GetAsync<TechnologyDto>($"technologies/{id}", ct);

        private async Task<T?> GetAsync<T>(string relativeUrl, CancellationToken ct) where T : class
        {
            var http = _httpFactory.CreateClient(HttpClientName);
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.ClientId}:{_options.ClientSecret}"));

            for (var attempt = 1; ; attempt++)
            {
                await ThrottleAsync(ct);
                using var request = new HttpRequestMessage(HttpMethod.Get, $"{_options.BaseUrl.TrimEnd('/')}/{relativeUrl}");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                using var response = await http.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                    return await response.Content.ReadFromJsonAsync<T>(ct)
                        ?? throw new HttpRequestException("API sàn đối tác trả về nội dung rỗng.");
                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;

                var retryable = response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500;
                if (!retryable || attempt >= MaxAttempts)
                    throw new HttpRequestException($"API sàn đối tác trả lỗi {(int)response.StatusCode} khi gọi {relativeUrl}.");

                var delay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(5 * Math.Pow(2, attempt - 1));
                await Task.Delay(delay > MaxRetryDelay ? MaxRetryDelay : delay, ct);
            }
        }

        private async Task ThrottleAsync(CancellationToken ct)
        {
            var wait = _nextRequestAt - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) await Task.Delay(wait, ct);
            _nextRequestAt = DateTime.UtcNow.AddMinutes(1.0 / Math.Max(1, _options.RequestsPerMinute));
        }
    }
}
