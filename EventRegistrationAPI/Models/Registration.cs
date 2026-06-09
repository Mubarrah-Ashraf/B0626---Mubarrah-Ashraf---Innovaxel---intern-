namespace EventRegistrationAPI.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserName { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsCancelled { get; set; } = false;
    }
}