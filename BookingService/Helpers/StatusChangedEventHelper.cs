using BookingService.Entities;
using BookingService.Infrastructure.Messaging.Contracts;

namespace BookingService.Helpers
{
    public static class StatusChangedEventHelper
    {
        public static BookingStatusChangedEvent CreateEvent(long bookingId, BookingStatus oldStatus, BookingStatus newStatus, DateTimeOffset changedAt)
        {
            return new BookingStatusChangedEvent
            {
                BookingId = bookingId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedAt = changedAt
            };
        }
    }
}
