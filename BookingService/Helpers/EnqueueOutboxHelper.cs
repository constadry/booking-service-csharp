using BookingService.Infrastructure.Data;
using System.Text.Json;

namespace BookingService.Helpers
{
    public class EnqueueOutboxHelper
    {
        private readonly OutboxMessageRepository _outboxRepository;
        public EnqueueOutboxHelper(OutboxMessageRepository outboxRepository)
        {
            _outboxRepository = outboxRepository;
        }

        public void Enqueue<T>(T message) where T : class
        {
            var messageType = typeof(T).AssemblyQualifiedName!;
            var payload = JsonSerializer.Serialize(message);
            var outboxMessage = _outboxRepository.CreateAndAdd(payload, messageType);
        }
    }
}
