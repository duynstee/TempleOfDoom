namespace TempleOfDoom.Domain;

public class ColoredDoor : DoorDecorator
{
    public string _color { get; }
    public ColoredDoor(IDoor wrappee, string color) : base(wrappee) => _color = color;

    public override bool CanPass(Player player, Room from) =>
        player.HasKey(_color) && base.CanPass(player, from);

    public override void Accept(IDoorVisitor v)
    {
        v.VisitColored(this);
        _wrappee.Accept(v);
    }
}

public class ToggleDoor : DoorDecorator
{
    private bool _open = false;
    public ToggleDoor(IDoor wrappee) : base(wrappee) { }

    public override bool IsOpen() => _open && base.IsOpen();
    public override void Toggle()
    {
        _open = !_open;
        base.Toggle();
    }

    public override void Accept(IDoorVisitor v)
    {
        v.VisitToggle(this);
        _wrappee.Accept(v);
    }
}

public class ClosingGate : DoorDecorator
{
    private bool _passed = false;
    public ClosingGate(IDoor wrappee) : base(wrappee) { }

    public override bool IsOpen() => !_passed && base.IsOpen();
    public override void OnPass()
    {
        _passed = true;
        base.OnPass();
    }

    public override void Accept(IDoorVisitor v)
    {
        v.VisitClosingGate(this);
        _wrappee.Accept(v);
    }
}

public class OpenOnOddDoor : DoorDecorator
{
    public OpenOnOddDoor(IDoor wrappee) : base(wrappee) { }

    public override bool CanPass(Player player, Room from) =>
        player.GetLives() % 2 != 0 && base.CanPass(player, from);

    public override void Accept(IDoorVisitor v)
    {
        v.VisitOpenOnOdd(this);
        _wrappee.Accept(v);
    }
}

public class OpenOnStonesDoor : DoorDecorator
{
    private int _noOfStones;
    public OpenOnStonesDoor(IDoor wrappee, int noOfStones) : base(wrappee) => _noOfStones = noOfStones;

    public override bool CanPass(Player player, Room from)
    {
        int stonesInRoom = from.CountStones();
        return stonesInRoom == _noOfStones && base.CanPass(player, from);
    }

    public override void Accept(IDoorVisitor v)
    {
        v.VisitOpenOnStones(this);
        _wrappee.Accept(v);
    }
}