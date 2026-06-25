namespace TempleOfDoom.Presentation;
using TempleOfDoom.Application;
using TempleOfDoom.Domain;
using TempleOfDoom.Infrastructure;

public class TempleApp
{
    public void Start()
    {
        string path = "Levels/TempleOfDoom.json";

        IReader reader = new FileReader();
        string data = reader.Read(path);

        string extension = Path.GetExtension(path);
        IParserStrategy parser = ParserFactory.GetInstance().GetParser(extension);
        TempleDTO dto = parser.Parse(data);

        Director director = new Director(new TempleBuilder());
        Temple temple = director.BuildTemple(dto);

        Player player = new Player(dto.player.startX, dto.player.startY, dto.player.lives);
        player.SetCurrentRoom(temple.GetRoom(dto.player.startRoomId));

        Game game = new Game(temple, player);
        game.Subscribe(new Renderer());

        InputHandler input = new InputHandler(game);

        game.Start();   // eerste render
        input.Run();
    }
}