using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Models;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        void CreateEvent(Event e);
        IQueryable<Event> GetEvents();
        Event? GetEvent(int id);
        void AddSession(Session session);
        IQueryable<Session> GetSessions(int eventId);
    }
}
