using System;

[Serializable]
public class PlayerNeeds
{
    public int Food { get; private set; } = 100;
    public int Water { get; private set; } = 100;
    public int Bladder { get; private set; }
    public bool EmbarrassmentPending { get; private set; }

    public int EnergyLimit => 4 - (Food == 0 ? 1 : 0) - (Water == 0 ? 1 : 0);

    public void FinishBattle()
    {
        Food = Clamp(Food - 5);
        Water = Clamp(Water - 10);
    }

    public void RestoreFood(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Food = Clamp(Food + amount);
    }

    public void RestoreWater(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Water = Clamp(Water + amount);
    }

    public void FinishRound(bool enemyNearby, bool bossNearby, bool wasHit)
    {
        int increase = bossNearby ? 20 : enemyNearby ? 10 : 0;
        if (wasHit) increase += 10;
        Bladder = Clamp(Bladder + increase);
        if (Bladder == 100) EmbarrassmentPending = true;
    }

    public bool Relieve(bool enemyNearby)
    {
        if (enemyNearby) return false;
        Bladder = Clamp(Bladder - 50);
        return true;
    }

    public bool CompleteEmbarrassment()
    {
        if (!EmbarrassmentPending) return false;
        Bladder = 30;
        EmbarrassmentPending = false;
        return true;
    }

    private static int Clamp(int value)
    {
        return Math.Max(0, Math.Min(100, value));
    }
}
