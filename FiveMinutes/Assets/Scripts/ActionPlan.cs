using System;
using System.Collections.Generic;

public enum ActionKind
{
    MoveUp,
    MoveDown,
    MoveLeft,
    MoveRight,
    Attack,
    Drink,
    Feed,
    Wait,
    Relieve,
    Embarrassment
}

public class ActionPlan
{
    private readonly List<ActionKind> actions = new List<ActionKind>();

    public IReadOnlyList<ActionKind> Actions => actions;
    public int EnergyLimit { get; }
    public int EnergyUsed { get; private set; }

    public ActionPlan(int energyLimit, bool embarrassment)
    {
        if (energyLimit < 0)
            throw new ArgumentOutOfRangeException(nameof(energyLimit));

        EnergyLimit = energyLimit;
        if (embarrassment)
            actions.Add(ActionKind.Embarrassment);
    }

    public bool Add(ActionKind action)
    {
        if (action == ActionKind.Embarrassment || actions.Count >= 3)
            return false;

        int cost = GetCost(action);
        if (EnergyUsed + cost > EnergyLimit)
            return false;

        actions.Add(action);
        EnergyUsed += cost;
        return true;
    }

    public void RemoveLast()
    {
        if (actions.Count == 0 || actions[actions.Count - 1] == ActionKind.Embarrassment)
            return;

        int last = actions.Count - 1;
        EnergyUsed -= GetCost(actions[last]);
        actions.RemoveAt(last);
    }

    public static int GetCost(ActionKind action)
    {
        switch (action)
        {
            case ActionKind.Attack: return 2;
            case ActionKind.Drink:
            case ActionKind.Feed:
            case ActionKind.Wait:
            case ActionKind.Embarrassment: return 0;
            default: return 1;
        }
    }
}
