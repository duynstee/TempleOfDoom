using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Room
    {
        private int _id;
        private int _width;
        private int _height;
        private List<Item> _items;

        public Room(int id, int width, int height)
        {
            _id = id;
            _width = width;
            _height = height;
            _items = new List<Item>();
        }

        public void AddItem(Item item) => _items.Add(item);
        public void RemoveItem(Item item) => _items.Remove(item);

        public Item GetItemAt(int x, int y)
        {
            return _items.FirstOrDefault(i => i.GetX() == x && i.GetY() == y );
        }

        // Game roept dit aan; Room handelt zijn eigen items af
        public void HandlePlayerAt(Player player, Temple temple)
        {
            Item item = GetItemAt(player.GetX(), player.GetY());
            item?.OnPlayerEnter(player, this, temple);
        }

        public int GetId() => _id;
        public int GetWidth() => _width;
        public int GetHeight() => _height;
    }
}
