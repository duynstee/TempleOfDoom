namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class Game : IGameMaster
{
    private Temple _temple;
    private Player _player;
    private List<IGameObserver> _subscribers = new();
    private bool _isRunning = true;
    private bool _isWon = false;
    private bool _isLost = false;

    public Game(Temple temple, Player player)
    {
        _temple = temple;
        _player = player;
    }

    public void MoveNorth() => Move(_player.GetX(), _player.GetY() - 1, _temple.GetNorthConnection(_player.GetCurrentRoom()));
    public void MoveSouth() => Move(_player.GetX(), _player.GetY() + 1, _temple.GetSouthConnection(_player.GetCurrentRoom()));
    public void MoveWest() => Move(_player.GetX() - 1, _player.GetY(), _temple.GetWestConnection(_player.GetCurrentRoom()));
    public void MoveEast() => Move(_player.GetX() + 1, _player.GetY(), _temple.GetEastConnection(_player.GetCurrentRoom()));


    private void Move(int newX, int newY, Connection conn)
    {
        Room current = _player.GetCurrentRoom();

        if (IsInsideRoom(current, newX, newY))
        {
            _player.SetPosition(newX, newY);
        }
        else if (conn != null && IsAtDoorway(current, newX, newY) && conn.CanPass(_player, current))
        {
            Room target = conn.GetTarget(current);
            conn.Pass();
            _player.SetCurrentRoom(target);
            PlaceAtOppositeEntrance(target, newX, newY, current);
        }
        // anders: muur, niks gebeurt

        _player.GetCurrentRoom().HandlePlayerAt(_player, _temple);
        CheckGameOver();
        NotifySubscribers();
    }

    private bool IsInsideRoom(Room room, int x, int y)
    {
        return x >= 0 && x < room.GetWidth() && y >= 0 && y < room.GetHeight();
    }

    private void PlaceAtOppositeEntrance(Room target, int oldNewX, int oldNewY, Room from)
    {
        int midX = target.GetWidth() / 2;
        int midY = target.GetHeight() / 2;

        // bepaald op basis van welke muur je uit de vorige kamer liep
        if (oldNewY < 0) _player.SetPosition(midX, target.GetHeight() - 1); // ging noord -> kom onderin
        else if (oldNewY >= from.GetHeight()) _player.SetPosition(midX, 0);                       // ging zuid -> kom bovenin
        else if (oldNewX < 0) _player.SetPosition(target.GetWidth() - 1, midY);  // ging west -> kom rechts
        else _player.SetPosition(0, midY);                       // ging oost -> kom links
    }
    private bool IsAtDoorway(Room room, int newX, int newY)
    {
        int midX = room.GetWidth() / 2;
        int midY = room.GetHeight() / 2;

        if (newY < 0 || newY >= room.GetHeight()) return newX == midX;  // noord/zuid muur: x moet midden zijn
        if (newX < 0 || newX >= room.GetWidth()) return newY == midY;  // west/oost muur: y moet midden zijn
        return false;
    }

    private void CheckGameOver()
    {
        if (!_player.IsAlive()) { _isLost = true; _isRunning = false; }
        if (_player.GetStones() >= 5) { _isWon = true; _isRunning = false; }
    }

    /// <summary>
    /// Voegt een extra item toe aan de opgegeven kamer en stelt vervolgens
    /// alle waarnemers op de hoogte. Onderdeel van de spelleider-interface
    /// <see cref="IGameMaster"/>.
    /// </summary>
    /// <param name="roomId">Het id van de kamer waarin het item geplaatst wordt.</param>
    /// <param name="item">Het toe te voegen item; null wordt genegeerd.</param>

    public void AddItem(int roomId, Item item)
    {
        if (item == null) return;
        _temple.GetRoom(roomId)?.AddItem(item);
        NotifySubscribers();
    }

    /// <summary>
    /// Abonneert een waarnemer (bijvoorbeeld de lokale renderer of een
    /// netwerk-meekijker) op spelwijzigingen.
    /// </summary>
    public void Subscribe(IGameObserver o) => _subscribers.Add(o);
    
    /// <summary>
    /// Heft het abonnement van een waarnemer op.
    /// </summary>
    public void Unsubscribe(IGameObserver o) => _subscribers.Remove(o);

    private void NotifySubscribers()
    {
        var state = new GameState(_player.GetCurrentRoom(), _player, _isWon, _isLost, _temple);
        foreach (var o in _subscribers) o.Update(state);
    }

    public bool IsRunning() => _isRunning;
    public Player GetPlayer() => _player;

    public void Start()
    {
        NotifySubscribers();   
    }

}