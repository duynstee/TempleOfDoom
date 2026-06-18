using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class DisappearingBoobyTrap : BoobyTrap
    {
        public DisappearingBoobyTrap(int x, int y, int damage) : base(x, y, damage) { }

        public override void OnPlayerEnter(Player player, Room room, Temple temple)
        {
            base.OnPlayerEnter(player, room, temple);   
            room.RemoveItem(this);                       
        }
    }
}
