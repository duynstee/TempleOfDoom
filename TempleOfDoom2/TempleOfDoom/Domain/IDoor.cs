namespace TempleOfDoom.Domain;

public interface IDoor
{
    bool CanPass(Player player, Room from);
    bool IsOpen();
    void OnPass();
    void Toggle();
    void Accept(IDoorVisitor visitor);
}