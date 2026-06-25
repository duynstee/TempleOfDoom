namespace TempleOfDoom.Infrastructure;
using System.Text.Json;

public class JSONParser : IParserStrategy
{
    public TempleDTO Parse(string data) =>
        JsonSerializer.Deserialize<TempleDTO>(data);
}