using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<EventItem> _events;

        public EventService()
        {
            // Mock data for initial testing and large dataset optimization
            _events = Enumerable.Range(1, 100).Select(i => new EventItem
            {
                Id = i,
                Name = $"Tech Conference {i}",
                Date = DateTime.Now.AddDays(i),
                Location = $"Room {100 + i}",
                AttendanceCount = 0
            }).ToList();
        }

        public List<EventItem> GetEvents() => _events;

        public EventItem? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public void RegisterAttendee(int eventId, RegistrationForm form)
        {
            var evt = GetEventById(eventId);
            if (evt != null)
            {
                // Simulating attendance tracking and state update
                evt.AttendanceCount++;
            }
        }
    }
}