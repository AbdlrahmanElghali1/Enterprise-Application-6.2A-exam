using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class EventDbRepository : IEventRepository
    {
        private readonly EventFlowDbContext _context;

        public EventDbRepository(EventFlowDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Event> GetAllEvents()
        {
            return _context.Events
                .Include(e => e.Sessions)
                .ToList();
        }

        public Event? GetEventById(int id)
        {
            return _context.Events
                .Include(e => e.Sessions)
                .FirstOrDefault(e => e.Id == id);
        }

        public void AddEvent(Event newEvent)
        {
            _context.Events.Add(newEvent);
            _context.SaveChanges();
        }

        public void AddSession(Session newSession)
        {
            _context.Sessions.Add(newSession);
            _context.SaveChanges();
        }

        public IEnumerable<Session> GetSessionsByEventId(int eventId)
        {
            return _context.Sessions
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.StartTime)
                .ToList();
        }
    }
}