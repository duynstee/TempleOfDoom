namespace TempleOfDoom.Domain;

public class Room
{
    private int _id;
    private int _width;
    private int _height;
    private List<Item> _items = new();

    public Room(int id, int width, int height)
    {
        _id = id;
        _width = width;
        _height = height;
    }

    public void AddItem(Item item) => _items.Add(item);
    public void RemoveItem(Item item) => _items.Remove(item);
    public Item? GetItemAt(int x, int y) => _items.FirstOrDefault(i => i.GetX() == x && i.GetY() == y);

    public void HandlePlayerAt(Player player, Temple temple)
    {
        Item item = GetItemAt(player.GetX(), player.GetY());
        item?.OnPlayerEnter(player, this, temple);
    }

    public int GetId() => _id;
    public int GetWidth() => _width;
    public int GetHeight() => _height;
    public int CountStones() => _items.Count(i => i is SankaraStone);
}