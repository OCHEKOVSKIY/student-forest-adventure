using System;

[Serializable]
public class Health
{
    public int Maximum { get; private set; }
    public int Current { get; private set; }
    public bool IsAlive => Current > 0;

    public event Action Died;

    public Health(int maximum)
    {
        if (maximum <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximum));

        Maximum = maximum;
        Current = maximum;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (!IsAlive)
            return;

        Current = Math.Max(0, Current - amount);
        if (!IsAlive)
            Died?.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (IsAlive)
            Current = Math.Min(Maximum, Current + amount);
    }
}
