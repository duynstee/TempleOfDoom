using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Temple
    {
        private Room[] _rooms;
        private Connection[] _connections;

        public Temple(Room[] rooms, Connection[] connections)
        {
            _rooms = rooms;
            _connections = connections;
        }

        public Room GetRoom(int id)
        {
            return _rooms.FirstOrDefault(r => r.GetId() == id);
        }

        public Connection GetConnection(Room from, Direction dir)
        {
            return _connections.FirstOrDefault(c => c.IsInDirection(from, dir));
        }

        public void ToggleDoorsInRoom(Room room)
        {
            foreach (var c in _connections)
            {
                if (c.Touches(room))
                {
                    c.ToggleDoor();
                }
            }
        }
    }
}
