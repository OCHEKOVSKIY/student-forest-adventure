namespace Game;

public sealed class GameSession
{
    private readonly Room finalRoom;
    public Character Player { get; }
    public Inventory Inventory { get; } = new();
    public Room CurrentRoom { get; private set; }
    public bool HasEnemy => CurrentRoom.Enemy?.IsAlive == true;
    public bool Won => CurrentRoom == finalRoom && !HasEnemy && Player.IsAlive;
    public bool IsOver => Won || !Player.IsAlive;

    internal GameSession(Character player, Room start, Room finalRoom)
    {
        Player = player;
        CurrentRoom = start;
        this.finalRoom = finalRoom;
    }

    public bool Move(string destination)
    {
        if (!CanAct() || HasEnemy || string.IsNullOrWhiteSpace(destination)) return false;
        var next = CurrentRoom.FindExit(destination.Trim());
        if (next == null || (next == finalRoom && !Inventory.Contains("ключ"))) return false;
        CurrentRoom = next;
        return true;
    }

    public bool Take(string item)
    {
        if (!CanAct() || HasEnemy || string.IsNullOrWhiteSpace(item)) return false;
        item = item.Trim().ToLowerInvariant();
        if (!CurrentRoom.RemoveItem(item)) return false;
        Inventory.Add(item);
        return true;
    }

    public bool UsePotion()
    {
        if (!CanUsePotion()) return false;
        Inventory.Remove("зелье");
        Player.Heal(35);
        if (HasEnemy) Player.TakeDamage(CurrentRoom.Enemy!.Damage);
        return true;
    }

    public bool Attack()
    {
        if (!CanAct() || !HasEnemy) return false;
        var enemy = CurrentRoom.Enemy!;
        enemy.TakeDamage(Player.Damage);
        if (enemy.IsAlive) Player.TakeDamage(enemy.Damage);
        return true;
    }

    private bool CanAct() => !IsOver;
    private bool CanUsePotion() => CanAct() && Player.Health < Player.MaxHealth && Inventory.Contains("зелье");
}
