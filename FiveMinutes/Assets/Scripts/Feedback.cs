using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Campus
{
    readonly Dictionary<Enemy,int> previous=new Dictionary<Enemy,int>();
    readonly Dictionary<Enemy,int> health=new Dictionary<Enemy,int>();
    readonly List<int> flashes=new List<int>();
    float effectTime;
    string result="";
    int healthChange, strike=-1;
    string actionText="";
    void BeforeTick()
    {
        previous.Clear(); health.Clear(); flashes.Clear();
        strike=-1;
        int slot=B.Tick-1;
        if(slot<B.Plan.Actions.Count && B.Plan.Actions[slot]==ActionKind.Attack)
            strike=B.Room.Actors[B.TargetAt(slot)].Cell;
        foreach(var e in B.Room.Actors.Where(a=>a.Hp.IsAlive)) {
            previous[e]=e.Cell;
            health[e]=e.Hp.Current;
            if(e.Strike==B.Tick) flashes.AddRange(B.Danger(e));
        }
        actionText="Такт "+B.Tick+"   •   "+(slot<B.Plan.Actions.Count?verbs[(int)B.Plan.Actions[slot]]:"Ждать");
    }
    void AfterTick(int hp,string info)
    {
        effectTime=Time.unscaledTime;
        healthChange=B.Hp.Current-hp;
        if(zone!=B.Zone) { previous.Clear(); flashes.Clear(); health.Clear(); strike=-1; }
        if(info!=B.Info || healthChange!=0 || strike>=0) result=B.Info;
        else if(flashes.Count>0) result="Уклонился!";
        else result=actionText;
        if(healthChange<0) Play(.43f);
        else if(strike>=0) Play(.65f);
        else if(info!=B.Info) Play(1.92f);
        else if(flashes.Count>0) Play(1.35f);
        else Play(.95f);
    }
    void FloatText(int cell,string label,float age,string color)
    {
        float x=30+72*(cell%11)-10;
        float y=221+72*(cell/11)-age*40;
        Box(x,y,92,31,Ink);
        Text(x,y-2,92,label,18,color,true);
    }
    void Effects()
    {
        float age=Time.unscaledTime-effectTime;
        if(age>.66f || age<0 || zone!=B.Zone) return;
        if(age<.34f) {
            foreach(int cell in flashes) {
                int x=30+72*(cell%11),y=244+72*(cell/11);
                int r=(int)(age*90)+4;
                Box(x+36-r,y+36-r,r*2,4,Coral);
                Box(x+36-r,y+36+r,r*2,4,Coral);
                Box(x+36-r,y+36-r,4,r*2,Coral);
                Box(x+36+r,y+36-r,4,r*2,Coral);
            }
            if(strike>=0 || healthChange<0) {
                int n=strike>=0?strike:B.Hero;
                for(int j=0;j<12;j++) {
                    float distance=12+age*147;
                    Box(66+72*(n%11)+Mathf.Cos(j*.524f)*distance,280+72*(n/11)+Mathf.Sin(j*.524f)*distance,7,7,j%2==0?Gold:White);
                }
            }
        }
        foreach(var pair in health) {
            int delta=pair.Value-pair.Key.Hp.Current;
            if(delta>0) FloatText(pair.Key.Cell,"−"+delta+" HP",age,Gold);
        }
        if(healthChange!=0) FloatText(B.Hero,(healthChange>0?"+":"")+healthChange+" HP",age,healthChange<0?Coral:Mint);
    }

    string Threat(Enemy e)
    {
        switch(e.Type) {
            case Kind.Fox: return "Прыжок и укус рядом • 3";
            case Kind.Rider: return e.Ride().Any()?"Рывок по линии • 2":"Выходит на линию";
            case Kind.Cleaner: return "Крест • пропуск хода • 2";
            case Kind.Monitor: return "Уйди от метки • −6 с • 3";
            case Kind.Tarot: return "Карта по метке • 2";
            default: return B.Fury?"Восемь клеток • 2":"Удар рядом • 2";
        }
    }
}
