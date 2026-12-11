namespace Game;

public sealed class Room
{
    private readonly List<string> items = new();
    private readonly Dictionary<string, Room> exits = new(StringComparer.OrdinalIgnoreCase);
    public string Name { get; }
    public string Description { get; }
    public Character? Enemy { get; }
    public IReadOnlyList<string> Items => items.AsReadOnly();
    public IReadOnlyCollection<string> Exits => Array.AsReadOnly(exits.Keys.ToArray());

    internal Room(string name, string description, Character? enemy = null, params string[] initialItems)
    {
        ValidateName(name);
        Name = name;
        Description = description;
        Enemy = enemy;
        items.AddRange(initialItems);
    }

    internal void Connect(string name, Room room) => exits.Add(name, room);
    internal Room? FindExit(string name) => exits.TryGetValue(name, out var room) ? room : null;

    internal bool RemoveItem(string name)
    {
        var item = items.Find(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        return item != null && items.Remove(item);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Укажите название комнаты", nameof(name));
    }
}
