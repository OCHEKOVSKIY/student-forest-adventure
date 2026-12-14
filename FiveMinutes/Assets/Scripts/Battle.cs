using System;
using System.Collections.Generic;
using System.Linq;
using static GridMap;
using static ActionKind;

public class Battle
{
    public const int Skip=77, Toilet=78, Coffee=79, Undo=80, Go=81, Next=82, Bun=83;
    public Health Hp { get; } = new Health(10);
    public PlayerNeeds Needs { get; } = new PlayerNeeds();
    public Hall[] Map { get; }
    public Hall Room => Map[Zone];
    public int Zone { get; private set; }
    public int Hero { get; private set; } = 33;
    public int Round { get; private set; }
    public int Tick { get; private set; }
    public int Seconds { get; private set; } = 300;
    public bool Cup { get; private set; } = true;
    public bool Pass { get; private set; }
    public bool Lunch { get; private set; }
    public bool Book { get; private set; }
    public bool Delivered { get; private set; }
    public bool Credit { get; private set; }
    public bool Won { get; private set; }
    public bool End => Won || Seconds<=0 || !Hp.IsAlive;
    public int Score => (Delivered?1:0)+(Credit?1:0)+(ate?1:0);
    public string Info { get; private set; }
    public string Talk { get; private set; }
    public ActionPlan Plan { get; private set; }
    public event Action<bool> Finished;
    readonly List<int> targets=new List<int>();
    readonly int seed;
    bool hit, ate;
    int boost, slippery;
    public Battle(int seed)
    {
        this.seed=seed;
        Map=Building.Create(seed);
        Enter(0,33);
        Begin();
    }

    void Enter(int zone,int start)
    {
        Zone=zone;
        Hero=start;
        Talk="";
        if(Room.Visited) { Info="Знакомый коридор."; return; }
        Room.Visited=true;
        foreach(var e in Room.Actors) e.Alert();
        if(Room.Actors.Count>0) Talk=Room.Actors[0].Line;
        Info=new[]{
            "Забери пропуск или иди сразу к выходу.",
            Pass ? "Пропуск есть. Иди к турникету." : "Временный пропуск у выхода: −30 с.",
            "Дзынь! Уведи самокат на квадробера.",
            "Обед лечит и даёт булку для зверя.",
            "Возьми книгу и верни на кафедру.",
            "Обойди лужи. В них теряешь действие.",
            "Отнеси книгу к З и кофе к Д.",
            "Последний шанс перекусить.",
            "Победи босса и войди в аудиторию."
        }[zone];
        if(zone==2) Talk="— Дорогу!   — Гав! Сам объезжай!";
        if(zone==6) Talk="— Карты сулят булочку.   — Гав?!";
        if(zone==8) Talk="— Охраняй дверь!   — За булку!";
        if(zone==3 || zone==5 || zone==7) {
            int roll=(seed >> (zone-3))%4;
            if(roll==0) { Seconds+=12; Talk="Пару перенесли! +12 секунд."; }
            if(roll==1) { boost=3; Talk="Поймал попутный поток. +1 энергия."; }
            if(roll==2) { Hp.Heal(2); Talk="Медсестра дала витаминку. +2 HP."; }
            if(roll==3) { Lunch=true; Talk="Одногруппник поделился булкой!"; }
        }
    }

    void Begin()
    {
        Round++;
        Fury=Zone==8 && Room.Actors[0].Hp.Current<=6;
        if(Round%3==0 && Room.Actors.Count>0) {
            var speaker=Room.Actors.Find(a=>a.Hp.IsAlive && a.Alerted && a.MaySpeak(Round));
            if(speaker!=null) Talk=speaker.Name+": "+speaker.Line;
        }
        hit=false;
        Tick=0;
        Plan=new ActionPlan(Needs.EnergyLimit+(boost>0?1:0),Needs.EmbarrassmentPending);
        if(boost>0) boost--;
        targets.Clear();
        if(Needs.EmbarrassmentPending) targets.Add(-1);
        if(slippery>0) { Plan.Add(Wait); targets.Add(-1); }
        foreach(var e in Room.Actors) e.Prepare(Hero);
    }

    public IEnumerable<int> Path()
    {
        for(int i=0;i<targets.Count;i++)
            if((int)Plan.Actions[i]<4) yield return targets[i];
    }
    public int Cursor => Path().DefaultIfEmpty(Hero).Last();
    public int TargetAt(int slot) => targets[slot];
    public bool Fury { get; private set; }
    public bool Slipping => slippery>0;
    public bool CanReach(int cell) => Adjacent(Cursor,cell) && !Room.Blocked(cell);
    public bool AtDoor => Path().Any(n=>n==43 || (Zone>0 && n==33));
    public string Reason(int code)
    {
        if(code==Undo) return "Нет действий для отмены";
        if(Plan.Actions.Count>=3) return "План готов. Нажми «Выполнить».";
        if(AtDoor) return "Дверь завершает ход.";
        if(code==Bun && !Room.Actors.Any(e=>e.Hp.IsAlive && e.Type==Kind.Fox))
            return "Булку можно дать квадроберу.";
        if(code>=0 && code<Count) {
            if(Room.Blocked(code)) return "Здесь не пройти.";
            if(!Adjacent(Cursor,code)) return Room.At(code)==null ?
                "Выбери клетку с зелёной меткой." : "Сначала подойди к врагу по стороне.";
            if(Room.At(code)!=null && Cup && !Plan.Actions.Contains(Drink) && Plan.Actions.Contains(Attack))
                return "С кофе доступен один удар.";
            if(code==43 && Zone==8 && Room.Actors[0].Hp.IsAlive) return "Сначала победи босса.";
        }
        return "";
    }
    bool Close(Enemy e) => e.Hp.IsAlive && Adjacent(Hero,e.Cell);
    public bool Input(int code)
    {
        if(End) return false;
        if(Tick>0) {
            if(code!=Next) return false;
            Step();
            return true;
        }
        if(code==Go) { Tick=1; return true; }
        if(code==Undo) {
            int n=Plan.Actions.Count;
            if(n<=(slippery>0?1:0)+(Needs.EmbarrassmentPending?1:0)) return false;
            Plan.RemoveLast();
            if(n==Plan.Actions.Count) return false;
            targets.RemoveAt(n-1);
            return true;
        }
        if(Reason(code)!="") return false;
        int target=-1;
        ActionKind action;
        if(code==Skip) action=Wait;
        else if(code==Toilet) action=Relieve;
        else if(code==Coffee && Cup && !Plan.Actions.Contains(Drink)) action=Drink;
        else if(code==Bun && Lunch && !Plan.Actions.Contains(Feed)) action=Feed;
        else if(code>=0 && code<Count && !Room.Blocked(code)) {
            var enemy=Room.At(code);
            if(enemy!=null) {
                if(Cup && !Plan.Actions.Contains(Drink) && Plan.Actions.Contains(Attack)) return false;
                target=Room.Actors.IndexOf(enemy);
                action=Attack;
            } else {
                if(!Adjacent(Cursor,code)) return false;
                int d=code-Cursor;
                action=d==1?MoveRight:d==-1?MoveLeft:d==11?MoveDown:MoveUp;
                target=code;
            }
        } else return false;
        if(!Plan.Add(action)) return false;
        while(targets.Count<Plan.Actions.Count-1) targets.Add(-1);
        targets.Add(target);
        return true;
    }

    void Tile()
    {
        switch(Room.Tile(Hero)) {
            case 'P': Pass=true; Info="Пропуск в кармане."; break;
            case 'T': Needs.Relieve(false); Info="Туалет. Нужда −50."; return;
            case 'F': ate=Lunch=true; Hp.Heal(4); Needs.RestoreFood(100); Info="Котлета +4 HP и булка с собой."; break;
            case 'W': Hp.Heal(2); Needs.RestoreWater(100); Info="Кулер. +2 HP."; break;
            case 'L': Book=true; Info="Книга для кафедры. Не потеряй!"; break;
            case 'D':
                if(!Cup) { Info="Кофе уже выпит."; return; }
                Delivered=true; Cup=false; Seconds+=30; Info="Кофе доставлен. +30 секунд!"; break;
            case 'Z':
                if(!Book) { Info="Книга осталась в библиотеке."; return; }
                Credit=true; Book=false; Seconds+=24; Hp.Heal(3); Info="Долг закрыт! +24 с и +3 HP."; break;
            case '~': slippery=1; Info="Скользко! Пропуск действия."; return;
            default: return;
        }
        Room.Taken.Add(Hero);
    }

    void Hurt(Enemy e,int amount)
    {
        e.Hp.TakeDamage(amount);
        Info=e.Name+" −"+amount;
        if(!e.Hp.IsAlive && e.Type==Kind.Boss) {
            Talk="Босс сдался! Выход открыт.";
            foreach(var a in Room.Actors) a.Stun(Round+1);
        }
    }

    void Act()
    {
        int i=Tick-1;
        var a=i<Plan.Actions.Count ? Plan.Actions[i] : Wait;
        if(a==Embarrassment) { Needs.CompleteEmbarrassment(); Info="Конфуз!"; return; }
        if(slippery>0) { slippery--; return; }
        if(a==Wait) return;
        if(a==Drink) { Cup=false; boost=4; Hp.Heal(2); Needs.RestoreWater(30); Info="Кофе! +2 HP, +1 энергия на 4 хода."; }
        else if(a==Relieve) Info=Needs.Relieve(Room.Actors.Any(Close)) ? "Стало легче!" : "Слишком близко!";
        else if(a==Feed) {
            var fox=Room.Actors.Find(e=>e.Type==Kind.Fox && e.Hp.IsAlive);
            if(fox==null) { Info="Некого кормить."; return; }
            Lunch=false;
            fox.Hp.TakeDamage(fox.Hp.Current);
            Talk="Спасибо! Ухожу на большую перемену.";
        } else if(a==Attack) {
            var e=Room.Actors[targets[i]];
            if(Close(e)) Hurt(e,2); else Info="Мимо. Встань по соседству.";
        } else {
            int next=targets[i];
            if(!Adjacent(Hero,next) || Room.At(next)!=null) { Info="Путь занят."; return; }
            Hero=next;
            Tile();
        }
    }
    int Approach(Enemy e)
    {
        foreach(int n in Around(e.Cell))
            if(n!=33 && n!=43 && n!=Hero && !Room.Blocked(n) && Room.At(n)==null
                && Distance(n,Hero)<Distance(e.Cell,Hero)) return n;
        return e.Cell;
    }

    public IEnumerable<int> Danger(Enemy e)
    {
        if(!e.Hp.IsAlive || e.Strike<Tick) return Array.Empty<int>();
        switch(e.Type) {
            case Kind.Rider: return e.Ride().TakeWhile(c=>!Room.Blocked(c));
            case Kind.Tarot: return new[]{e.Mark};
            case Kind.Cleaner:
                return Enumerable.Range(0,Count).Where(c=>!Room.Blocked(c) &&
                    (c/11==e.Cell/11 || c%11==e.Cell%11));
            case Kind.Monitor: return Around(e.Mark).Append(e.Mark);
            case Kind.Fox: return Around(Tick<=1 && e.StunnedRound!=Round ? Approach(e) : e.Cell);
            default:
                if(!Fury) return Around(e.Cell);
                return Around(e.Cell).Concat(new[]{28,30,50,52});
        }
    }

    void EnemyTurn(Enemy e)
    {
        if(Tick==1 && e.Type==Kind.Fox && e.StunnedRound!=Round) e.Move(Approach(e));
        if(Tick==1 && e.Type==Kind.Rider && !e.Ride().Any()) {
            int n=e.Cell+Math.Sign(Hero/11-e.Cell/11)*11;
            if(n!=Hero && n!=33 && n!=43 && Room.At(n)==null && !Room.Blocked(n)) e.Move(n);
            return;
        }
        if(Tick!=e.Strike) return;
        if(e.Type==Kind.Rider) {
            foreach(int n in Danger(e).ToArray()) {
                var other=Room.At(n);
                if(other!=null) {
                    Hurt(other,2);
                    if(e.MaySpeak(Round)) Talk="— У меня приоритет!   — Ты в вузе!";
                    return;
                }
                if(n==Hero) { Damage(2); return; }
                if(n==33 || n==43) return;
                e.Move(n);
            }
            return;
        }
        if(e.Type==Kind.Tarot && Room.At(e.Mark)!=null) {
            Hurt(Room.At(e.Mark),2);
            return;
        }
        if(!Danger(e).Contains(Hero)) return;
        if(e.Type==Kind.Cleaner) { slippery=1; Info="Мокрый пол! Минус действие."; }
        else if(e.Type==Kind.Monitor) { Seconds-=6; Info="Перекличка! −6 секунд."; }
        else Damage(e.Type==Kind.Boss ? 3 : e.Type==Kind.Fox ? 1 : 2);
    }

    void Damage(int amount)
    {
        Hp.TakeDamage(amount);
        hit=true;
        Info="Получено урона: "+amount;
    }

    void Step()
    {
        Act();
        foreach(var e in Room.Actors) if(!End && e.Hp.IsAlive) EnemyTurn(e);
        bool forward=Hero==43 && Path().Contains(43);
        bool back=Hero==33 && Zone>0 && Path().Contains(33);
        if(Tick<3 && !forward && !back && !End) { Tick++; return; }
        Needs.FinishRound(Room.Actors.Any(Close),Room.Actors.Any(e=>e.Type==Kind.Boss && Close(e)),hit);
        Seconds=Math.Max(0,Seconds-5);
        if(!End && forward) {
            if(Zone==8) {
                Won=!Room.Actors[0].Hp.IsAlive;
                if(!Won) Info="Сначала победи босса!";
            } else {
                if(Zone==1 && !Pass) { Seconds=Math.Max(0,Seconds-30); Pass=true; }
                if(!Room.Settled) { Needs.FinishBattle(); Room.Settled=true; }
                if(!End) Enter(Zone+1,33);
            }
        } else if(!End && back) Enter(Zone-1,43);
        if(End) { Tick=0; Finished?.Invoke(Won); }
        else Begin();
    }
}
