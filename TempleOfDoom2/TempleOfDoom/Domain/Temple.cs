namespace TempleOfDoom.Domain;

public class Temple
{
    private Room[] _rooms;
    private Connection[] _connections;

    public Temple(Room[] rooms, Connection[] connections)
    {
        _rooms = rooms;
        _connections = connections;
    }

    public Room GetRoom(int id) => _rooms.FirstOrDefault(r => r.GetId() == id);

    public Connection GetNorthConnection(Room from) => Find(from, Direction.NORTH);
    public Connection GetSouthConnection(Room from) => Find(from, Direction.SOUTH);
    public Connection GetEastConnection(Room from) => Find(from, Direction.EAST);
    public Connection GetWestConnection(Room from) => Find(from, Direction.WEST);

    private Connection Find(Room from, Direction dir) =>
        _connections.FirstOrDefault(c => c.IsInDirection(from, dir));

    public void ToggleDoorsInRoom(Room room)
    {
        foreach (var c in _connections)
            if (c.Touches(room)) c.ToggleDoor();
    }

    public bool HasNorthDoor(Room room) => GetNorthConnection(room) != null;
    public bool HasSouthDoor(Room room) => GetSouthConnection(room) != null;
    public bool HasEastDoor(Room room) => GetEastConnection(room) != null;
    public bool HasWestDoor(Room room) => GetWestConnection(room) != null;
}