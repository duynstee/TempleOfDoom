namespace TempleOfDoom.Presentation;
using TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class Renderer : IGameObserver
{
    public void Update(GameState state)
    {
        Console.Clear();
        if (state.IsWon) { Console.WriteLine("Gewonnen! Je hebt alle stenen."); return; }
        if (state.IsLost) { Console.WriteLine("Game over."); return; }
        Render(state);
    }

    private void Render(GameState state)
    {
        Room room = state.Player.GetCurrentRoom();
        int w = room.GetWidth();
        int h = room.GetHeight();

        // muur eromheen: van -1 tot en met w (resp. h)
        for (int y = -1; y <= h; y++)
        {
            for (int x = -1; x <= w; x++)
            {
                if (x == -1 || x == w || y == -1 || y == h)
                {
                    Console.Write("# ");                        // muur
                }
                else if (x == state.Player.GetX() && y == state.Player.GetY())
                {
                    Console.Write("X ");                        // speler
                }
                else
                {
                    Item item = room.GetItemAt(x, y);
                    Console.Write(item != null ? SymbolFor(item) + " " : "  ");
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine($"Levens: {state.Player.GetLives()}   Stenen: {state.Player.GetStones()}");
        Console.WriteLine($"Positie: ({state.Player.GetX()}, {state.Player.GetY()})  Kamer: {room.GetId()}");
    }

    private char SymbolFor(Item item)
    {
        return item switch
        {
            DisappearingBoobyTrap => '@',   // moet vóór BoobyTrap
            BoobyTrap => 'O',
            SankaraStone => 'S',
            Key => 'K',
            PressurePlate => 'T',
            _ => '?'
        };
    }
}