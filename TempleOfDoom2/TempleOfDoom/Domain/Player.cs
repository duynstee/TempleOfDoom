namespace TempleOfDoom.Domain;

public class Player
{
    private int _lives;
    private int _x;
    private int _y;
    private Room _currentRoom;
    private List<Key> _keys = new();
    private int _stones;

    public Player(int x, int y, int lives)
    {
        _x = x;
        _y = y;
        _lives = lives;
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

    public void SetCurrentRoom(Room room) => _currentRoom = room;
    public Room GetCurrentRoom() => _currentRoom;

    public void SetPosition(int x, int y) { _x = x; _y = y; }
    public int GetX() => _x;
    public int GetY() => _y;
}