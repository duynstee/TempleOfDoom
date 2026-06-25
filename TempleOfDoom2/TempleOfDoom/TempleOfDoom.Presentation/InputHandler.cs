namespace TempleOfDoom.Presentation;
using TempleOfDoom.Application;

public class InputHandler
{
    private Game _game;

    public InputHandler(Game game) => _game = game;

    public void Run()
    {
        while (_game.IsRunning())
        {
            HandleInput();
        }
    }

    public void HandleInput()
    {
        var key = Console.ReadKey(true);
        switch (key.Key)
        {
            case ConsoleKey.UpArrow: _game.MoveNorth(); break;
            case ConsoleKey.DownArrow: _game.MoveSouth(); break;
            case ConsoleKey.LeftArrow: _game.MoveWest(); break;
            case ConsoleKey.RightArrow: _game.MoveEast(); break;
        }
    }
}