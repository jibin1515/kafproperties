using Kafproperties.Application.Analytics;

namespace Kafproperties.Web.Analytics
{
    public sealed class AnalyticsWriterService : BackgroundService
    {
        private readonly AnalyticsIngestService _ingest;
        private readonly AnalyticsReportService _reports;
        private readonly ILogger<AnalyticsWriterService> _log;

        public AnalyticsWriterService(AnalyticsIngestService ingest, AnalyticsReportService reports, ILogger<AnalyticsWriterService> log)
        {
            _ingest = ingest;
            _reports = reports;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var flusher = FlushPeriodicallyAsync(stoppingToken);
            var warmUp = WarmUpAsync(stoppingToken);
            try
            {
                await foreach (var work in _ingest.Reader.ReadAllAsync(stoppingToken))
                    await RunAsync(work, stoppingToken);
            }
            catch (OperationCanceledException) { }

            using var drain = new CancellationTokenSource(TimeSpan.FromSeconds(4));
            while (_ingest.Reader.TryRead(out var work) && !drain.IsCancellationRequested)
                await RunAsync(work, drain.Token);

            try { await _ingest.FlushCrawlerHitsAsync(drain.Token); } catch { }
            await Task.WhenAll(flusher, warmUp);
        }

        private async Task RunAsync(Func<IAnalyticsStore, CancellationToken, Task> work, CancellationToken ct)
        {
            try { await work(_ingest.Store, ct); }
            catch (OperationCanceledException) { }
            catch (Exception ex) { _log.LogWarning(ex, "Analytics write failed."); }
        }

        private async Task WarmUpAsync(CancellationToken ct)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(3), ct);
                await _reports.WarmUpAsync(ct);
            }
            catch (OperationCanceledException) { }
        }

        private async Task FlushPeriodicallyAsync(CancellationToken ct)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
            try
            {
                while (await timer.WaitForNextTickAsync(ct))
                    await _ingest.FlushCrawlerHitsAsync(ct);
            }
            catch (OperationCanceledException) { }
        }
    }
}
