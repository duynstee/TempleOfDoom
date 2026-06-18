using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class Item
    {
        protected int _x;
        protected int _y;

        protected Item(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public abstract void OnPlayerEnter(Player player, Room room, Temple temple);
        public int GetX() => _x;
        public int GetY() => _y;
    }
}
