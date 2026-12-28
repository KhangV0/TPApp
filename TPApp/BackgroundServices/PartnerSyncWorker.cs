using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TPApp.Configuration;
using TPApp.Data;
using TPApp.Services.PartnerSync;

namespace TPApp.BackgroundServices
{
    /// <summary>Yêu cầu chạy tay từ CMS, xử lý trong PartnerSyncWorker để không giữ request.</summary>
    public class PartnerSyncTrigger
    {
        private readonly SemaphoreSlim _signal = new(0, 1);
        private int _busy;
        private volatile bool _full;

        public bool IsBusy => Volatile.Read(ref _busy) == 1;

        /// <summary>false = đang có lần chạy khác.</summary>
        public bool TryRequest(bool full)
        {
            if (!TryBegin()) return false;
            _full = full;
            _signal.Release();
            return true;
        }

        internal bool TryBegin() => Interlocked.CompareExchange(ref _busy, 1, 0) == 0;
        internal void End() => Volatile.Write(ref _busy, 0);
        internal bool Full => _full;
        internal Task<bool> WaitAsync(TimeSpan timeout, CancellationToken ct) => _signal.WaitAsync(timeout, ct);
    }

    /// <summary>Lấy tin sàn đối tác mỗi ngày một lần (PartnerSync:Enabled) hoặc khi CMS yêu cầu.</summary>
    public class PartnerSyncWorker : BackgroundService
    {
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan RetryAfterFailure = TimeSpan.FromHours(1);

        private readonly IServiceScopeFactory _scopes;
        private readonly PartnerSyncTrigger _trigger;
        private readonly ILogger<PartnerSyncWorker> _logger;

        public PartnerSyncWorker(IServiceScopeFactory scopes, PartnerSyncTrigger trigger, ILogger<PartnerSyncWorker> logger)
        {
            _scopes = scopes;
            _trigger = trigger;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var manual = await _trigger.WaitAsync(CheckInterval, stoppingToken);
                    if (!manual && (!await IsDueAsync(stoppingToken) || !_trigger.TryBegin())) continue;
                    try
                    {
                        using var scope = _scopes.CreateScope();
                        await scope.ServiceProvider.GetRequiredService<PartnerSyncService>()
                            .RunAsync(manual && _trigger.Full, stoppingToken);
                    }
                    finally
                    {
                        _trigger.End();
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    // Không để lỗi mạng/DB làm dừng cả ứng dụng.
                    _logger.LogError(ex, "PartnerSync failed");
                }
            }
        }

        private async Task<bool> IsDueAsync(CancellationToken ct)
        {
            using var scope = _scopes.CreateScope();
            var options = scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<PartnerSyncOptions>>().Value;
            if (!options.Enabled) return false;
            var state = await scope.ServiceProvider.GetRequiredService<AppDbContext>().PartnerSyncStates.AsNoTracking()
                .FirstOrDefaultAsync(x => x.SiteId == options.SiteId, ct);
            return IsDue(DateTime.Now, options.DailyHour, state?.LastSuccessAt, state?.LastAttemptAt);
        }

        public static bool IsDue(DateTime now, int dailyHour, DateTime? lastSuccess, DateTime? lastAttempt) =>
            now.Hour >= dailyHour
            && (lastSuccess == null || lastSuccess.Value.Date < now.Date)
            && (lastAttempt == null || lastAttempt.Value <= now - RetryAfterFailure);
    }
}
