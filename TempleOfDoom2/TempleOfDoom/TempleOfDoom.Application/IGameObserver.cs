namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

/// <summary>
/// Programmeerinterface voor het meekijken op afstand.
/// Een externe module (bijvoorbeeld een netwerkverbinding naar een andere
/// computer) implementeert deze interface en abonneert zich via
/// <see cref="Game.Subscribe"/>. De module ontvangt dan na elke
/// spelwijziging dezelfde GameState als de lokale speler, en wordt dus
/// even vaak bijgewerkt als het scherm van de speler zelf.
/// </summary>
public interface IGameObserver
{
    /// <summary>
    /// Wordt aangeroepen door Game na elke wijziging in de spelstand
    /// (beweging, item-interactie, gewonnen of verloren).
    /// </summary>
    /// <param name="state">
    /// Momentopname van de huidige spelstand: de actieve kamer, de speler,
    /// en of het spel gewonnen of verloren is.
    /// </param>
    void Update(GameState state);
}