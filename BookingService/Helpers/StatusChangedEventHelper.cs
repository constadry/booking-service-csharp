using BookingService.Entities;
using BookingService.Infrastructure.Messaging.Contracts;

namespace BookingService.Helpers
{
    public static class StatusChangedEventHelper
    {
        public static BookingStatusChangedEvent CreateEvent(long bookingId, BookingStatus newStatus, BookingStatus oldStatus, DateTimeOffset changedAt)
        {
            return new BookingStatusChangedEvent
            {
                BookingId = bookingId,
                NewStatus = newStatus,
                OldStatus = oldStatus,
                ChangedAt = changedAt
            };
        }
    }
}
