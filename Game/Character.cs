namespace Game;

public sealed class Character
{
    public string Name { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Damage { get; }
    public bool IsAlive => Health > 0;

    public Character(string name, int health, int damage)
    {
        ValidateName(name);
        ValidatePositive(health, nameof(health));
        ValidatePositive(damage, nameof(damage));
        Name = name.Trim();
        Health = health;
        MaxHealth = health;
        Damage = damage;
    }

    public void TakeDamage(int amount)
    {
        ValidateNonNegative(amount);
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        ValidateNonNegative(amount);
        if (IsAlive) Health = (int)Math.Min(MaxHealth, (long)Health + amount);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Укажите имя", nameof(name));
    }

    private static void ValidatePositive(int value, string name)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(name);
    }

    private static void ValidateNonNegative(int value)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
    }
}
