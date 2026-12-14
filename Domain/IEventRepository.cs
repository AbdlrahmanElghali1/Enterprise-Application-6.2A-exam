namespace Domain
{
    public interface IEventRepository
    {
        IEnumerable<Event> GetAllEvents();
        Event? GetEventById(int id);
        void AddEvent(Event newEvent);
        void AddSession(Session newSession);
        IEnumerable<Session> GetSessionsByEventId(int eventId);
    }
}