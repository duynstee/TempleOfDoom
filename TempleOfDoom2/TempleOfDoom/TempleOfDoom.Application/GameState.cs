namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class GameState
{
    public Room Room { get; }
    public Player Player { get; }
    public bool IsWon { get; }
    public bool IsLost { get; }

    public GameState(Room room, Player player, bool isWon, bool isLost)
    {
        Room = room;
        Player = player;
        IsWon = isWon;
        IsLost = isLost;
    }
}