using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Connection
    {
        private Room _north;
        private Room _east;
        private Room _south;
        private Room _west;
        private IDoor _door;

        public Connection(Room north, Room east, Room south, Room west, IDoor door)
        {
            _north = north;
            _east = east;
            _south = south;
            _west = west;
            _door = door;
        }
    }
}
