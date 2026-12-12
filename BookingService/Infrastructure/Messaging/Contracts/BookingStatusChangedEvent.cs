using BookingService.Entities;

namespace BookingService.Infrastructure.Messaging.Contracts
{
    public class BookingStatusChangedEvent
    {
        public long BookingId { get; init; }

        public BookingStatus OldStatus { get; init; }

        public BookingStatus NewStatus { get; init; }

        public DateTimeOffset ChangedAt { get; init; }
        public Guid EventId { get; init; }
    }
}
