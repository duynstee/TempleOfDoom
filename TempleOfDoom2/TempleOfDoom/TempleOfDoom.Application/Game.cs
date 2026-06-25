namespace TempleOfDoom.Application;
using TempleOfDoom.Domain;

public class Game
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
        else if (conn != null && conn.CanPass(_player, current))
        {
            // we staan bij een muur-opening met een doorgang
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

    private void CheckGameOver()
    {
        if (!_player.IsAlive()) { _isLost = true; _isRunning = false; }
        if (_player.GetStones() >= 5) { _isWon = true; _isRunning = false; }
    }

    public void AddItem(int roomId, Item item)
    {
        if (item == null) return;
        _temple.GetRoom(roomId)?.AddItem(item);
        NotifySubscribers();
    }

    public void Subscribe(IGameObserver o) => _subscribers.Add(o);
    public void Unsubscribe(IGameObserver o) => _subscribers.Remove(o);

    private void NotifySubscribers()
    {
        var state = new GameState(_player.GetCurrentRoom(), _player, _isWon, _isLost);
        foreach (var o in _subscribers) o.Update(state);
    }

    public bool IsRunning() => _isRunning;
    public Player GetPlayer() => _player;

    public void Start()
    {
        NotifySubscribers();   
    }
}