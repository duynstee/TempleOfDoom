namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

public interface IGameObserver
{
    void Update(GameState state);
}