using Common.Interfaces;
using Common.Models;
using DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class EventDbRepository : IEventRepository
    {
        private EventDbContext _context;
        
        public EventDbRepository(EventDbContext context)
        {
            _context = context;
        }

        public void AddSession(Session session)
        {
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public void CreateEvent(Event e)
        {
            _context.Events.Add(e);
            _context.SaveChanges();
        }

        public Event? GetEvent(int id)
        {
            return _context.Events.SingleOrDefault(e => e.Id == id);
        }

        public IQueryable<Event> GetEvents()
        {
            return _context.Events;
        }

        public IQueryable<Session> GetSessions(int eventId)
        {
            return _context.Sessions.Where(s => s.EventId == eventId);
        }
    }
}
