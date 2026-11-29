using BookingService.Entities;
using BookingService.Infrastructure.Messaging.Contracts;

namespace BookingService.Helpers
{
    public static class StatusChangedEventHelper
    {
        public static BookingStatusChangedEvent CreateEvent(Booking booking, DateTimeOffset changedAt)
        {
            return new BookingStatusChangedEvent
            {
                BookingId = booking.Id,
                OldStatus = booking.Status,
                ChangedAt = changedAt
            };
        }
    }
}
