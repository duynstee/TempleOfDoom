using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class SankaraStone : Item
    {
        public SankaraStone(int x, int y) : base(x, y) { }

        public override void OnPlayerEnter(Player player, Room room, Temple temple)
        {
            player.AddStone();
            room.RemoveItem(this);
        }
    }
}
