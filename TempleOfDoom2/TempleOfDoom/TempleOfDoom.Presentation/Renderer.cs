namespace TempleOfDoom.Presentation;

using TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class Renderer : IGameObserver
{
    public void Update(GameState state)
    {
        Console.Clear();
        if (state.IsWon) { Write("Gewonnen!\n", ConsoleColor.Green); return; }
        if (state.IsLost) { Write("Game over.\n", ConsoleColor.Red); return; }
        Render(state);
    }

    private void Render(GameState state)
    {
        Room room = state.Player.GetCurrentRoom();
        Temple temple = state.Temple;
        int w = room.GetWidth();
        int h = room.GetHeight();

        for (int y = -1; y <= h; y++)
        {
            for (int x = -1; x <= w; x++)
            {
                if (x == -1 || x == w || y == -1 || y == h)
                {
                    DrawWallOrDoor(x, y, w, h, room, temple);
                }
                else if (x == state.Player.GetX() && y == state.Player.GetY())
                {
                    Write("X ", ConsoleColor.White);
                }
                else
                {
                    Item item = room.GetItemAt(x, y);
                    if (item != null) DrawItem(item);
                    else Console.Write("  ");
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine($"Levens: {state.Player.GetLives()}   Stenen: {state.Player.GetStones()} / 5");
        DrawLegend();
    }

    private void DrawWallOrDoor(int x, int y, int w, int h, Room room, Temple temple)
    {
        bool isMidX = (x == w / 2);
        bool isMidY = (y == h / 2);
        Connection conn = null;
        bool horizontal = true;

        if (y == -1 && isMidX) { conn = temple.GetNorthConnection(room); horizontal = true; }
        else if (y == h && isMidX) { conn = temple.GetSouthConnection(room); horizontal = true; }
        else if (x == -1 && isMidY) { conn = temple.GetWestConnection(room); horizontal = false; }
        else if (x == w && isMidY) { conn = temple.GetEastConnection(room); horizontal = false; }

        if (conn != null)
        {
            var visitor = new DoorSymbolVisitor(horizontal);
            conn.AcceptDoorVisitor(visitor);
            Write(visitor.Symbol + " ", visitor.Color);
        }
        else
        {
            Write("# ", ConsoleColor.Yellow);
        }
    }

    private void DrawItem(Item item)
    {
        switch (item)
        {
            case DisappearingBoobyTrap: Write("@ ", ConsoleColor.DarkRed); break;
            case BoobyTrap: Write("O ", ConsoleColor.DarkRed); break;
            case SankaraStone: Write("S ", ConsoleColor.Yellow); break;
            case Key k: Write("K ", ColorFor(k.GetColor())); break;
            case PressurePlate: Write("T ", ConsoleColor.Cyan); break;
            default: Console.Write("? "); break;
        }
    }

    private ConsoleColor ColorFor(string color) => color switch
    {
        "red" => ConsoleColor.Red,
        "green" => ConsoleColor.Green,
        "blue" => ConsoleColor.Blue,
        _ => ConsoleColor.White
    };

    private void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    private void DrawLegend()
    {
        Console.WriteLine("Legenda:");
        Write("X ", ConsoleColor.White); Console.WriteLine("= speler");
        Write("S ", ConsoleColor.Yellow); Console.WriteLine("= sankara stone");
        Write("K ", ConsoleColor.Red); Console.WriteLine("= sleutel (in kleur)");
        Write("O ", ConsoleColor.DarkRed); Console.WriteLine("= boobytrap");
        Write("@ ", ConsoleColor.DarkRed); Console.WriteLine("= verdwijnende boobytrap");
        Write("T ", ConsoleColor.Cyan); Console.WriteLine("= drukplaat");
        Write("# ", ConsoleColor.Yellow); Console.WriteLine("= muur");
        Write("= ", ConsoleColor.Gray); Console.WriteLine("/ | = deur (in kleur)");
        Write("\u22A5 ", ConsoleColor.Cyan); Console.WriteLine("= toggle-deur");
        Write("\u2229 ", ConsoleColor.Magenta); Console.WriteLine("= closing gate");
    }
}