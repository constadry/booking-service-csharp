using BookingService.Entities;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Rebus.Bus;
using System.Text.Json;

namespace BookingService.BackgroundJobs
{
    public class OutboxProcessorJob : BackgroundService
    {
        private readonly IDbContextFactory<BookingDbContext> _factory;
        private readonly IBus _bus;
        private readonly ILogger<OutboxProcessorJob> _log;

        public OutboxProcessorJob(IDbContextFactory<BookingDbContext> factory, IBus bus, ILogger<OutboxProcessorJob> log)
        {
            _factory = factory; _bus = bus; _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var ctx = await _factory.CreateDbContextAsync(stoppingToken);
                    await using var tx = await ctx.Database.BeginTransactionAsync(stoppingToken);

                    var rows = await ctx.OutboxMessages
                        .Where(x => x.ProcessedAt == null)
                        .OrderBy(x => x.CreatedAt)
                        .Take(100)
                        .ToListAsync(stoppingToken);

                    if (rows.Count == 0)
                    {
                        await tx.CommitAsync(stoppingToken);
                        await Task.Delay(TimeSpan.FromMilliseconds(200), stoppingToken);
                        continue;
                    }

                    foreach (var row in rows)
                    {
                        try
                        {
                            var payload = JsonSerializer.Deserialize<Booking>(row.Payload);
                            await _bus.Send(payload);
                            row.ProcessedAt = DateTimeOffset.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            _log.LogError(ex, "outbox send failed {Id}", row.Id);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "outbox processing failed");
                }
            }
        }
    }
}
