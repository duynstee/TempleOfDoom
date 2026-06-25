namespace TempleOfDoom.Domain;

public class Connection
{
    private Room _north;
    private Room _east;
    private Room _south;
    private Room _west;
    private IDoor _door;

    public Connection(Room north, Room east, Room south, Room west, IDoor door)
    {
        _north = north;
        _east = east;
        _south = south;
        _west = west;
        _door = door;
    }

    public bool IsInDirection(Room from, Direction dir)
    {
        if (from == _south && dir == Direction.NORTH) return true;
        if (from == _north && dir == Direction.SOUTH) return true;
        if (from == _west && dir == Direction.EAST) return true;
        if (from == _east && dir == Direction.WEST) return true;
        return false;
    }

    public Room GetTarget(Room from)
    {
        if (from == _north) return _south;
        if (from == _south) return _north;
        if (from == _east) return _west;
        if (from == _west) return _east;
        return null;
    }

    public bool CanPass(Player player, Room from) => _door.IsOpen() && _door.CanPass(player, from);
    public void Pass() => _door.OnPass();
    public bool Touches(Room room) => _north == room || _east == room || _south == room || _west == room;
    public void ToggleDoor() => _door.Toggle();

    public void AcceptDoorVisitor(IDoorVisitor visitor) => _door.Accept(visitor);
}