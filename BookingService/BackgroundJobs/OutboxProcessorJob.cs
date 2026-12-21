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
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {

                    using var scope = _scopeFactory.CreateScope();
                    var ctx = scope.ServiceProvider.GetRequiredService<BookingDbContext>();

                    var bus = scope.ServiceProvider.GetRequiredService<IBus>();

                    var rows = await ctx.OutboxMessages
                        .Where(x => x.ProcessedAt == null)
                        .OrderBy(x => x.CreatedAt)
                        .Take(100)
                        .ToListAsync(stoppingToken);

                    foreach (var row in rows)
                    {
                        try
                        {
                            int errors = 0;

                            Type? type = Type.GetType(row.MessageType);
                            if (type == null)
                            {
                                _log.LogError("outbox message type not found {Type}", row.MessageType);
                                errors++;
                                if (errors > 10)
                                {
                                    _log.LogError("too many errors, stopping outbox processing");
                                    continue;
                                };
                                continue;
                            }

                            var payload = JsonSerializer.Deserialize(row.Payload, type!);
                            await bus.Publish(payload);
                            row.ProcessedAt = DateTimeOffset.UtcNow;
                        }
                        catch (Exception ex)
                        {
                            _log.LogError(ex, "outbox send failed {Id}", row.Id);
                        }
                    }

                    await ctx.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "outbox processing failed");
                }

                await timer.WaitForNextTickAsync(stoppingToken);
            }
        }
    }
}
