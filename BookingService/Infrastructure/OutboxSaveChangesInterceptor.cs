using BookingService.Entities;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;

namespace BookingService.Infrastructure
{
    public sealed class OutboxSaveChangesInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var ctx = (BookingDbContext)eventData.Context!;
            var entries = ctx.ChangeTracker.Entries<Booking>()
                             .Where(e => e.State == EntityState.Modified)
                             .ToList();

            foreach (var e in entries)
            {
                var outbox = new OutboxMessage
                {
                    MessageType = "Booking",
                    Payload = JsonSerializer.Serialize(e),
                    CreatedAt = DateTimeOffset.UtcNow,
                };
                ctx.OutboxMessages.Add(outbox);
            }
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
