namespace TempleOfDoom.Domain;

public class TempleBuilder : ITempleBuilder
{
    private List<Room> _rooms = new();
    private List<Connection> _connections = new();

    public void Reset()
    {
        _rooms = new();
        _connections = new();
    }

    public void BuildRoom(int id, int width, int height) =>
        _rooms.Add(new Room(id, width, height));

    public void BuildItem(int roomId, Item item) =>
        _rooms.First(r => r.GetId() == roomId).AddItem(item);

    public void BuildConnection(int? north, int? east, int? south, int? west, IDoor door)
    {
        Room n = north.HasValue ? Get(north.Value) : null;
        Room e = east.HasValue ? Get(east.Value) : null;
        Room s = south.HasValue ? Get(south.Value) : null;
        Room w = west.HasValue ? Get(west.Value) : null;
        _connections.Add(new Connection(n, e, s, w, door));
    }

    private Room Get(int id) => _rooms.First(r => r.GetId() == id);

    public Temple GetResult() => new Temple(_rooms.ToArray(), _connections.ToArray());
}