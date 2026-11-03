using TPApp.Data;
using TPApp.Entities;
using TPApp.Services.OpenApi;

namespace TPApp.BackgroundServices
{
    /// <summary>Ghi nhật ký request Open API từ ApiRequestLogQueue xuống DB theo lô.</summary>
    public class ApiRequestLogWriter : BackgroundService
    {
        private const int MaxBatchSize = 200;

        private readonly ApiRequestLogQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ApiRequestLogWriter> _logger;

        public ApiRequestLogWriter(ApiRequestLogQueue queue, IServiceScopeFactory scopeFactory, ILogger<ApiRequestLogWriter> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var batch = new List<ApiRequestLog>(MaxBatchSize);
            try
            {
                while (await _queue.Reader.WaitToReadAsync(stoppingToken))
                {
                    while (batch.Count < MaxBatchSize && _queue.Reader.TryRead(out var item))
                        batch.Add(item);

                    await FlushAsync(batch);
                }
            }
            catch (OperationCanceledException)
            {
                // Shutting down — ghi nốt phần còn lại.
                while (_queue.Reader.TryRead(out var item)) batch.Add(item);
                await FlushAsync(batch);
            }
        }

        private async Task FlushAsync(List<ApiRequestLog> batch)
        {
            if (batch.Count == 0) return;
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.ApiRequestLogs.AddRange(batch);
                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không ghi được {Count} dòng ApiRequestLogs", batch.Count);
            }
            finally
            {
                batch.Clear();
            }
        }
    }
}
