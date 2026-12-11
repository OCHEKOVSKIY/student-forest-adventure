namespace Game;

public sealed class Inventory
{
    private readonly List<string> items = new();
    public IReadOnlyList<string> Items => items.AsReadOnly();

    public bool Contains(string name) => items.Contains(name, StringComparer.OrdinalIgnoreCase);

    internal void Add(string name)
    {
        ValidateItem(name);
        items.Add(name);
    }

    internal bool Remove(string name)
    {
        var item = items.Find(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        return item != null && items.Remove(item);
    }

    private static void ValidateItem(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Пустое название предмета", nameof(name));
    }
}
