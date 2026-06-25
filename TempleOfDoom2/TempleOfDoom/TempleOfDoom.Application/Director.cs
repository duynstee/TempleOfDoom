namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;
using TempleOfDoom.Infrastructure;

public class Director
{
    private ITempleBuilder _builder;

    public Director(ITempleBuilder builder) => _builder = builder;

    public Temple BuildTemple(TempleDTO dto)
    {
        _builder.Reset();

        foreach (var r in dto.rooms)
        {
            _builder.BuildRoom(r.id, r.width, r.height);
            if (r.items != null)
                foreach (var i in r.items)
                    _builder.BuildItem(r.id, MapItem(i));
        }

        foreach (var c in dto.connections)
            _builder.BuildConnection(c.NORTH, c.EAST, c.SOUTH, c.WEST, BuildDoor(c.doors));

        return _builder.GetResult();
    }

    private Item MapItem(ItemDTO dto)
    {
        return dto.type switch
        {
            "boobytrap" => new BoobyTrap(dto.x, dto.y, dto.damage ?? 0),
            "disappearing boobytrap" => new DisappearingBoobyTrap(dto.x, dto.y, dto.damage ?? 0),
            "sankara stone" => new SankaraStone(dto.x, dto.y),
            "key" => new Key(dto.x, dto.y, dto.color),
            "pressure plate" => new PressurePlate(dto.x, dto.y),
            _ => throw new NotSupportedException($"Onbekend item: {dto.type}")
        };
    }

    private IDoor BuildDoor(DoorDTO[] doors)
    {
        IDoor door = new BaseDoor();
        if (doors == null) return door;
        foreach (var d in doors)
        {
            door = d.type switch
            {
                "colored" => new ColoredDoor(door, d.color),
                "toggle" => new ToggleDoor(door),
                "closing gate" => new ClosingGate(door),
                "open on odd" => new OpenOnOddDoor(door),
                "open on stones in room" => new OpenOnStonesDoor(door, d.no_of_stones ?? 0),
                _ => throw new NotSupportedException($"Onbekende deur: {d.type}")
            };
        }
        return door;
    }
}