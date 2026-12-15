namespace BookingService.Entities
{
    public class OutboxMessage
    {
        public long Id { get; set; }
        public string MessageType { get; set; }
        public string Payload { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? ProcessedAt { get; set; }
    }
}
