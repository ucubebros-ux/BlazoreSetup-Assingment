namespace EventEase.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string? EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public decimal TicketPrice { get; set; }
        public int AvailableSeats { get; set; }
        public int RegisteredAttendees { get; set; } = 0;

        // Validation method
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(EventName) &&
                   !string.IsNullOrWhiteSpace(Location) &&
                   EventDate > DateTime.Now &&
                   AvailableSeats > 0 &&
                   TicketPrice >= 0;
        }
    }
}
