using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class BoobyTrap : Item
    {
        protected int _damage;

        public BoobyTrap(int x, int y, int damage) : base(x, y)
        {
            _damage = damage;
        }

        public override void OnPlayerEnter(Player player, Room room, Temple temple)
        {
            player.TakeDamage(_damage);
        }
    }
}
