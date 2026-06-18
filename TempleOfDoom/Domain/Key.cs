using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Key : Item
    {
        private string _color;

        public Key(int x, int y, string color) : base(x, y)
        {
            _color = color;
        }

        public override void OnPlayerEnter(Player player, Room room, Temple temple)
        {
            player.AddKey(this);
            room.RemoveItem(this);
        }

        public string GetColor() => _color;
    }
}
