using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<Event> _events = new();
        private List<Registration> _registrations = new();

        public EventService()
        {
            InitializeMockData();
        }

        // Get all events with efficient caching
        public List<Event> GetAllEvents()
        {
            return _events.OrderBy(e => e.EventDate).ToList();
        }

        // Get event by ID
        public Event? GetEventById(int eventId)
        {
            return _events.FirstOrDefault(e => e.EventId == eventId);
        }

        // Add new event with validation
        public bool AddEvent(Event evt)
        {
            if (evt == null || !evt.IsValid())
                return false;

            evt.EventId = _events.Any() ? _events.Max(e => e.EventId) + 1 : 1;
            _events.Add(evt);
            return true;
        }

        // Register user for event
        public bool RegisterForEvent(Registration registration)
        {
            if (registration == null || !registration.IsValid())
                return false;

            var evt = GetEventById(registration.EventId);
            if (evt == null || evt.AvailableSeats <= 0)
                return false;

            registration.RegistrationId = _registrations.Any() ? _registrations.Max(r => r.RegistrationId) + 1 : 1;
            registration.RegistrationDate = DateTime.Now;
            _registrations.Add(registration);
            
            // Update event's registered attendees
            evt.RegisteredAttendees++;
            evt.AvailableSeats--;
            
            return true;
        }

        // Get registrations for user
        public List<Registration> GetUserRegistrations(string email)
        {
            return _registrations
                .Where(r => r.Email == email)
                .OrderByDescending(r => r.RegistrationDate)
                .ToList();
        }

        // Get all attendees for an event
        public List<Registration> GetEventAttendees(int eventId)
        {
            return _registrations
                .Where(r => r.EventId == eventId)
                .ToList();
        }

        // Mark attendance
        public bool MarkAttendance(int registrationId)
        {
            var registration = _registrations.FirstOrDefault(r => r.RegistrationId == registrationId);
            if (registration != null)
            {
                registration.IsAttended = true;
                return true;
            }
            return false;
        }

        // Initialize mock data
        private void InitializeMockData()
        {
            _events = new List<Event>
            {
                new Event
                {
                    EventId = 1,
                    EventName = "Annual Tech Conference 2024",
                    EventDate = DateTime.Now.AddDays(15),
                    Location = "New York Convention Center",
                    Description = "Join industry leaders for keynote speeches and networking opportunities.",
                    TicketPrice = 199.99m,
                    AvailableSeats = 500,
                    RegisteredAttendees = 0
                },
                new Event
                {
                    EventId = 2,
                    EventName = "Blazor Workshop",
                    EventDate = DateTime.Now.AddDays(22),
                    Location = "San Francisco Tech Hub",
                    Description = "Learn modern web development with Blazor and C#.",
                    TicketPrice = 99.99m,
                    AvailableSeats = 100,
                    RegisteredAttendees = 0
                },
                new Event
                {
                    EventId = 3,
                    EventName = "Cloud Computing Masterclass",
                    EventDate = DateTime.Now.AddDays(30),
                    Location = "Seattle Microsoft Office",
                    Description = "Deep dive into cloud architecture and Azure services.",
                    TicketPrice = 149.99m,
                    AvailableSeats = 75,
                    RegisteredAttendees = 0
                },
                new Event
                {
                    EventId = 4,
                    EventName = "AI & Machine Learning Summit",
                    EventDate = DateTime.Now.AddDays(45),
                    Location = "Boston Innovation Park",
                    Description = "Explore the future of AI with hands-on sessions.",
                    TicketPrice = 249.99m,
                    AvailableSeats = 200,
                    RegisteredAttendees = 0
                }
            };
        }
    }
}
