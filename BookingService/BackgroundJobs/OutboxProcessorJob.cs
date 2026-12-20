using BookingService.Entities;
using BookingService.Infrastructure.Data;
using BookingService.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Rebus.Bus;
using System.Text.Json;

namespace BookingService.BackgroundJobs
{
    public class OutboxProcessorJob : BackgroundService
    {
        private readonly ILogger<OutboxProcessorJob> _log;
        private readonly IServiceScopeFactory _scopeFactory;

        public OutboxProcessorJob(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessorJob> log)
        {
            _log = log;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    using var ctx = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
                    await using var tx = await ctx.Database.BeginTransactionAsync(stoppingToken);

                    var _bus = scope.ServiceProvider.GetRequiredService<IBus>();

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
                            Type type = Type.GetType(row.MessageType)!;
                            var payload = JsonSerializer.Deserialize(row.Payload, type!);
                            await _bus.Publish(payload);
                            row.ProcessedAt = DateTimeOffset.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            _log.LogError(ex, "outbox send failed {Id}", row.Id);
                        }
                    }

                    await ctx.SaveChangesAsync(stoppingToken);
                    await tx.CommitAsync(stoppingToken);
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "outbox processing failed");
                }
            }
        }
    }
}
