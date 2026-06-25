namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class GameState
{
    public Room Room { get; }
    public Player Player { get; }
    public bool IsWon { get; }
    public bool IsLost { get; }
    public Temple Temple { get; }

    public GameState(Room room, Player player, bool isWon, bool isLost, Temple temple)
    {
        Room = room;
        Player = player;
        IsWon = isWon;
        IsLost = isLost;
        Temple = temple;
    }
}