using BookingService.Entities;

namespace BookingService.Infrastructure.Data
{
    public class OutboxMessageRepository
    {
        private readonly BookingDbContext _context;

        public OutboxMessageRepository(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<OutboxMessage> CreateAndAddAsync(string payload, string type)
        {
            var outbox = new OutboxMessage
            {
                MessageType = type,
                Payload = payload,
                CreatedAt = DateTimeOffset.UtcNow,
            };
            _context.OutboxMessages.Add(outbox);

            await _context.SaveChangesAsync();

            return outbox;
        }
    }
}
