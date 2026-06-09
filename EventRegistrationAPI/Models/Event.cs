namespace EventRegistrationAPI.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalSeats { get; set; }
        public DateTime EventDate { get; set; }

        public int RegisteredCount { get; set; } = 0;
    }
}