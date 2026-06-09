using EventRegistrationAPI.Data;
using EventRegistrationAPI.Models;

namespace EventRegistrationAPI.Services
{
    public class EventService
    {
        // Create 
        public string CreateEvent(Event ev)
        {
            if (DataStore.Events.Any(e => e.Name == ev.Name))
                return "Event name must be unique";

            if (ev.TotalSeats <= 0)
                return "Total seats must be greater than 0";

            if (ev.EventDate <= DateTime.Now)
                return "Event date must be in the future";

            ev.Id = DataStore.Events.Count + 1;
            DataStore.Events.Add(ev);
            DataStore.Save();

            return "Event created successfully";
        }

        // Register 
        public string RegisterUser(int eventId, string userName)
        {
            var ev = DataStore.Events.FirstOrDefault(e => e.Id == eventId);
            if (ev == null) return "Event not found";

            if (ev.RegisteredCount >= ev.TotalSeats)
                return "Event is full";

            if (DataStore.Registrations.Any(r => r.EventId == eventId && r.UserName == userName && !r.IsCancelled))
                return "User already registered";

            ev.RegisteredCount++;

            DataStore.Registrations.Add(new Registration
            {
                Id = DataStore.Registrations.Count + 1,
                EventId = eventId,
                UserName = userName,
                Timestamp = DateTime.Now
            });

            DataStore.Save();
            return "Registration successful";
        }

        // Canceln
        public string CancelRegistration(int eventId, string userName)
        {
            var reg = DataStore.Registrations
                .FirstOrDefault(r => r.EventId == eventId && r.UserName == userName && !r.IsCancelled);

            if (reg == null) return "Registration not found";

            reg.IsCancelled = true;

            var ev = DataStore.Events.FirstOrDefault(e => e.Id == eventId);
            if (ev != null && ev.RegisteredCount > 0)
                ev.RegisteredCount--;

            DataStore.Save();
            return "Registration cancelled";
        }

        // getdetails
        public object GetEvents(bool onlyUpcoming)
        {
            var events = DataStore.Events.AsQueryable();

            if (onlyUpcoming)
                events = events.Where(e => e.EventDate > DateTime.Now);

            return events.Select(e => new
            {
                e.Id,
                e.Name,
                e.EventDate,
                e.TotalSeats,
                AvailableSeats = e.TotalSeats - e.RegisteredCount,
                e.RegisteredCount
            }).OrderBy(e => e.EventDate);
        }
    }
}