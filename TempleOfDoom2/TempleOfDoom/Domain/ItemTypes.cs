using System;

namespace TempleOfDoom.Domain;

public class BoobyTrap : Item
{
    protected int _damage;
    public BoobyTrap(int x, int y, int damage) : base(x, y) => _damage = damage;

    public override void OnPlayerEnter(Player player, Room room, Temple temple)
    {
        player.TakeDamage(_damage);
    }
}

public class DisappearingBoobyTrap : BoobyTrap
{
    public DisappearingBoobyTrap(int x, int y, int damage) : base(x, y, damage) { }

    public override void OnPlayerEnter(Player player, Room room, Temple temple)
    {
        base.OnPlayerEnter(player, room, temple);
        room.RemoveItem(this);
    }
}

public class SankaraStone : Item
{
    public SankaraStone(int x, int y) : base(x, y) { }

    public override void OnPlayerEnter(Player player, Room room, Temple temple)
    {
        player.AddStone();
        room.RemoveItem(this);
    }
}

public class Key : Item
{
    private string _color;
    public Key(int x, int y, string color) : base(x, y) => _color = color;

    public override void OnPlayerEnter(Player player, Room room, Temple temple)
    {
        player.AddKey(this);
        room.RemoveItem(this);
    }

    public string GetColor() => _color;
}

public class PressurePlate : Item
{
    public PressurePlate(int x, int y) : base(x, y) { }

    public override void OnPlayerEnter(Player player, Room room, Temple temple)
    {
        temple.ToggleDoorsInRoom(room);
    }
}