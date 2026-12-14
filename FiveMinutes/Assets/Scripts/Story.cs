using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public partial class Campus
{
    int scene=-1;
    float opened;
    readonly HashSet<int> seen=new HashSet<int>();
    readonly string[] speakers={"Лера  /  староста","Лера  /  староста","Самокатчик","Тётя Зина","Таролог","Тётя Зина","Лера  /  староста","Самокатчик","Макс  /  талисман вуза","Лера  /  староста"};
    readonly int[] portraits={5,5,2,4,1,4,5,2,3,5};
    readonly string[] lines={
        "Ты где?! Экзамен перенесли в 404-ю. Через пять минут закрывают дверь. И твой пропуск опять у гардеробщицы!",
        "Стой! Сначала пропуск. А потом распишись за шторы. Никто не уйдёт, пока я не сверю список!",
        "Осторожно! У меня доставка на четвёртый этаж, тормоза на первом. Эй, рыжий, не беги за мной!",
        "Не топай по мокрому! Котлеты ещё есть. Булку в карман спрячь, а то опять прибежит этот на четвереньках.",
        "Выпала Башня. Это к отчислению. Хотя погоди… Ты просто не вернул первый том на кафедру.",
        "Я пол помыла, а он на самокате! Вот сейчас как махну шваброй, оба поедете обратно.",
        "Препод ищет свою книгу. И, кажется, ты обещал принести ему кофе. Только не говори, что уже выпил!",
        "Я бы тебя подвёз, но тут перекличка. Если спросят, ты меня не видел. Дзынь!",
        "Мне сказали держать дверь, пока не снимут ролик ко дню открытых дверей. А лапы я снять не могу. Помоги!",
        "Ты успел! Макс наконец снял костюм. Преподаватель смотрит на часы и тянется за твоей зачёткой."
    };
    string Reply()
    {
        switch(scene) {
            case 0: return "Я у входа. Заберу ID и побегу через корпус Б.";
            case 1: return B.Pass ? "Вот мой пропуск. А шторы у вас с 1987 года!" : "Выпишите временный. Ладно, потеряю полминуты.";
            case 2: return "Отойду с полосы. Пусть рыжий сам разбирается.";
            case 3: return "Мне комплекс с собой. И булочку отдельно.";
            case 4: return "Точно! Захвачу книгу с отметкой «Т.1».";
            case 5: return "Пережду взмах сбоку. Через лужи не пойду.";
            case 6: return B.Cup ? "Кофе ещё тёплый. Где тут стол преподавателя?" : "Кофе был отличный. Надеюсь, он не спросит.";
            case 7: return "Если что, я уже в аудитории.";
            case 8: return "Собью застёжки и отойду, пока ты машешь лапами.";
            default: return B.Score==3 ? "И кофе, и книга, и обед. Вот это я понимаю, зачёт!" :
                B.Credit ? "Вот ваша книга. Можно мне билет полегче?" : "Можно я сначала отдышусь, а потом возьму билет?";
        }
    }

    void Cut(int id)
    {
        if(!seen.Add(id)) return;
        scene=id;
        opened=Time.unscaledTime;
        Play(1.7f);
    }

    void Dialogue()
    {
        float age=Time.unscaledTime-opened;
        float slide=1-Mathf.SmoothStep(0,1,age*2);
        int place=Mathf.Min(scene,8);
        Text(68,34,900,scene==9?"ПОСЛЕ ЗВОНКА":$"КОРПУС Б     /     {place+1:00}     /     {B.Map[place].Name}",24,Gold);
        Text(1020,34,190,$"{B.Seconds/60:00}:{B.Seconds%60:00}",27,Mint,true);
        GUI.DrawTexture(new Rect(68,102,1144,217),PixelArt.Hallway(place));
        Box(68,319,1144,104,"6B6251");
        for(int i=0;i<14;i++) Box(68+i*82,319,3,104,"514B41");
        Box(68,367,1144,3,"514B41");
        GUI.DrawTexture(new Rect(162-slide*255,167+Mathf.Sin(age*4)*4,245,245),PixelArt.Actor(6));
        GUI.DrawTexture(new Rect(848+slide*255,136+Mathf.Sin(age*6)*6,277,277),PixelArt.Actor(portraits[scene]));
        if(scene==2 || scene==8) GUI.DrawTexture(new Rect(480+Mathf.PingPong(age*130,180),275,140,140),PixelArt.Actor(0));
        Box(68,423,1144,265,Panel);
        Box(68,423,8,265,Gold);
        Text(107,441,1020,speakers[scene],25,Gold);
        font.wordWrap=true;
        font.fontSize=27;
        font.fontStyle=FontStyle.Normal;
        font.normal.textColor=C(White);
        font.alignment=TextAnchor.UpperLeft;
        GUI.Label(new Rect(107,497,1050,123),lines[scene],font);
        font.wordWrap=false;
        if(age>.35f) Text(107,622,1070,"Я    /    "+Reply(),21,Mint);
        if(Button(808,724,404,scene==9?"Посмотреть итог":scene==0?"Найти пропуск":"Дальше",Gold)) scene=-1;
        if(Button(68,724,300,"Пропустить сцену")) scene=-1;
    }

    int Goal()
    {
        char tile='E';
        if(B.Zone==0 && !B.Pass) tile='P';
        if(B.Zone==3 && !B.Room.Taken.Contains(12)) tile='F';
        if(B.Zone==4 && !B.Book && !B.Credit) tile='L';
        if(B.Zone==6) tile=B.Cup?'D':B.Book?'Z':'E';
        if(B.Zone==8 && B.Room.Actors[0].Hp.IsAlive) return B.Room.Actors[0].Cell;
        return B.Room.Layout.IndexOf(tile);
    }

    string Objective(int goal)
    {
        if(B.Zone==8 && B.Room.Actors[0].Hp.IsAlive)
            return B.Fury?"Финал • уйди за кольцо до такта 2":"Сбей застёжки • бей и отступай";
        if(goal!=43) return Tip(B.Room.Tile(goal));
        if(B.Zone==1 && !B.Pass) return "Временный пропуск у выхода • −30 с";
        return B.Zone==8?"Зайди в аудиторию 404":"К выходу  >>   "+B.Map[B.Zone+1].Name;
    }

    int Suggest(int goal)
    {
        var q=new Queue<int>();
        var visited=new HashSet<int>{goal};
        q.Enqueue(goal);
        while(q.Count>0) {
            int p=q.Dequeue();
            foreach(int n in GridMap.Around(p)) {
                if(n==B.Cursor) return p;
                if(!visited.Add(n) || B.Room.Blocked(n) || B.Room.At(n)!=null || B.Room.Tile(n)=='~') continue;
                q.Enqueue(n);
            }
        }
        return -1;
    }
}
