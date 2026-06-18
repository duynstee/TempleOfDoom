using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class PressurePlate : Item
    {
        public PressurePlate(int x, int y) : base(x, y) { }

        public override void OnPlayerEnter(Player player, Room room, Temple temple)
        {
            temple.ToggleDoorsInRoom(room);
        }
    }
}
