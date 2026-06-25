namespace TempleOfDoom.Domain;

public abstract class DoorDecorator : IDoor
{
    protected IDoor _wrappee;

    protected DoorDecorator(IDoor wrappee) => _wrappee = wrappee;

    public virtual bool CanPass(Player player, Room from) => _wrappee.CanPass(player, from);
    public virtual bool IsOpen() => _wrappee.IsOpen();
    public virtual void OnPass() => _wrappee.OnPass();
    public virtual void Toggle() => _wrappee.Toggle();
    public abstract void Accept(IDoorVisitor visitor);
}