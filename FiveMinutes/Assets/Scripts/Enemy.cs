using System;
using System.Linq;
using System.Collections.Generic;

public enum Kind { Fox, Tarot, Rider, Boss, Cleaner, Monitor }

public static class GridMap
{
    public const int Width = 11, Count = 77;
    public static int Distance(int a, int b) =>
        Math.Abs(a % Width - b % Width) + Math.Abs(a / Width - b / Width);
    public static bool Adjacent(int a, int b) => b >= 0 && b < Count && Distance(a,b)==1;
    public static IEnumerable<int> Around(int cell)
    {
        foreach (int offset in new[] { -1,1,-Width,Width })
            if (Adjacent(cell,cell+offset)) yield return cell+offset;
    }
}

public class Enemy
{
    public Kind Type { get; }
    public int Cell { get; private set; }
    public Health Hp { get; }
    public bool Alerted { get; private set; }
    public int StunnedRound { get; private set; }
    public int Mark { get; private set; }
    int lane;
    public int NextLine { get; private set; }
    public int Strike => Type==Kind.Fox || Type==Kind.Monitor ? 3 : 2;
    public string Name => names[(int)Type];
    public string Line => lines[(int)Type];
    static readonly string[] names={"Квадробер","Таролог","Самокатчик","Фурри-босс","Тётя Зина","Староста"};
    static readonly string[] lines={
        "Р-р! А булочка есть?", "Вижу пересдачу. Или это моя?",
        "Дзынь! Тормоза на стипендии!", "Без зачётки? Тогда танцуем!",
        "Я тут только что помыла!", "Кто ещё не сдал на шторы?"
    };
    public Enemy(Kind type,int cell)
    {
        Type=type;
        Cell=cell;
        Hp=new Health(new[]{4,3,3,12,4,4}[(int)type]);
    }
    public void Alert() => Alerted=true;
    public void Stun(int round) => StunnedRound=round;
    public void Prepare(int hero) { Mark=hero; lane=Cell; }
    public bool MaySpeak(int round)
    {
        if(round<NextLine) return false;
        NextLine=round+3;
        return true;
    }
    public void Move(int next)
    {
        if(GridMap.Adjacent(Cell,next)) Cell=next;
    }
    public IEnumerable<int> Ride()
    {
        if(lane/11!=Mark/11 && lane%11!=Mark%11) yield break;
        int step=Math.Sign(Mark-Cell)*(Cell/11==Mark/11 ? 1 : 11);
        int pos=Cell;
        for(int i=0;i<3 && GridMap.Adjacent(pos,pos+step);i++) {
            pos+=step;
            yield return pos;
        }
    }
}
