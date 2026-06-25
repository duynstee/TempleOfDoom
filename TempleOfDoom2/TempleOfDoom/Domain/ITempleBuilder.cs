namespace TempleOfDoom.Domain;

public interface ITempleBuilder
{
    void Reset();
    void BuildRoom(int id, int width, int height);
    void BuildItem(int roomId, Item item);
    void BuildConnection(int? north, int? east, int? south, int? west, IDoor door);
    Temple GetResult();
}