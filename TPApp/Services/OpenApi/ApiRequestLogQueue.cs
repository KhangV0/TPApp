using System.Threading.Channels;
using TPApp.Entities;

namespace TPApp.Services.OpenApi
{
    /// <summary>
    /// Hàng đợi in-memory cho nhật ký request Open API.
    /// Middleware chỉ enqueue (không chờ DB); ApiRequestLogWriter ghi theo lô.
    /// </summary>
    public class ApiRequestLogQueue
    {
        private readonly Channel<ApiRequestLog> _channel = Channel.CreateBounded<ApiRequestLog>(
            new BoundedChannelOptions(10_000)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
            });

        public void Enqueue(ApiRequestLog log) => _channel.Writer.TryWrite(log);

        public ChannelReader<ApiRequestLog> Reader => _channel.Reader;
    }
}
