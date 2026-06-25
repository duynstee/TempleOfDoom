namespace TempleOfDoom.Infrastructure;

public interface IParserStrategy
{
    TempleDTO Parse(string data);
}