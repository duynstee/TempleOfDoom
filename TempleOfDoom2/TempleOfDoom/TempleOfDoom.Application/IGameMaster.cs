namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

/// <summary>
/// Programmeerinterface voor een spelleider op afstand.
/// Een externe module (bijvoorbeeld een netwerkverbinding naar een andere
/// computer) gebruikt deze interface om tijdens het spel extra items aan de
/// wereld toe te voegen. De module communiceert uitsluitend via deze
/// interface met de bestaande spelfunctionaliteit en hoeft de interne
/// werking van <see cref="Game"/> niet te kennen.
/// </summary>
public interface IGameMaster
{
    /// <summary>
    /// Voegt tijdens het spel een extra item toe aan een bestaande kamer.
    /// Na het toevoegen worden alle waarnemers (zie <see cref="IGameObserver"/>)
    /// op de hoogte gebracht, zodat ook meekijkers de nieuwe situatie meteen zien.
    /// </summary>
    /// <param name="roomId">Het id van de kamer waarin het item geplaatst wordt.</param>
    /// <param name="item">Het toe te voegen item.</param>
    void AddItem(int roomId, Item item);
}