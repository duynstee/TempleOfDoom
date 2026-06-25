namespace TempleOfDoom.Infrastructure;

public class ParserFactory
{
    private static ParserFactory _instance;
    public static ParserFactory GetInstance() => _instance ??= new ParserFactory();
    private ParserFactory() { }

    public IParserStrategy GetParser(string extension)
    {
        return extension.ToLower() switch
        {
            ".json" => new JSONParser(),
            ".xml" => new XMLParser(),
            _ => throw new NotSupportedException($"Onbekend formaat: {extension}")
        };
    }
}