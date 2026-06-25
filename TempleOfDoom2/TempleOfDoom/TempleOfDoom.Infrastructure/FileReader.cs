namespace TempleOfDoom.Infrastructure;

public class FileReader : IReader
{
    public string Read(string path) => File.ReadAllText(path);
}