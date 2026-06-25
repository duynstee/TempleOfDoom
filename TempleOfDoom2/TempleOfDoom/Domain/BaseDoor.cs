namespace TempleOfDoom.Domain;

public class BaseDoor : IDoor
{
    public bool CanPass(Player player, Room from) => true;
    public bool IsOpen() => true;
    public void OnPass() { }
    public void Toggle() { }
    public void Accept(IDoorVisitor visitor) => visitor.VisitBase(this);
}