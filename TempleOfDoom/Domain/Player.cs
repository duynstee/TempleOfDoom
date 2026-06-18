using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Player
    {
        private int _lives;
        private int _x;
        private int _y;
        private List<Key> _keys;
        private int _stones;

        public Player(int x, int y, int lives)
        {
            _x = x;
            _y = y;
            _lives = lives;
            _keys = new List<Key>();
            _stones = 0;
        }

        public void TakeDamage(int amount)
        {
            _lives -= amount;
            if (_lives < 0) _lives = 0;
        }

        public bool IsAlive() => _lives > 0;
        public int GetLives() => _lives;

        public void AddStone() => _stones++;
        public int GetStones() => _stones;

        public void AddKey(Key key) => _keys.Add(key);
        public bool HasKey(string color) => _keys.Any(k => k.GetColor() == color);

        public void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public int GetX() => _x;
        public int GetY() => _y;
    }
}
