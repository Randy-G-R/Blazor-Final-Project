using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        public List<EventModel> GetEvents()
        {
            return new List<EventModel>
            {
                new EventModel
                {
                    Id = 1,
                    Name = "Tech Conference 2026",
                    Date = new DateTime(2026, 6, 15),
                    Location = "New York",
                    Description = "A conference for developers and tech enthusiasts."
                },

                new EventModel
                {
                    Id = 2,
                    Name = "Music Festival",
                    Date = new DateTime(2026, 7, 10),
                    Location = "Los Angeles",
                    Description = "Outdoor music festival featuring live bands."
                },

                new EventModel
                {
                    Id = 3,
                    Name = "Startup Meetup",
                    Date = new DateTime(2026, 8, 5),
                    Location = "San Francisco",
                    Description = "Networking event for startups and investors."
                }
            };
        }

        public EventModel? GetEventById(int id)
        {
            return GetEvents().FirstOrDefault(e => e.Id == id);
        }
    }
}