using UnityEngine;
using System.IO;
using System.Linq;

public partial class Campus : MonoBehaviour
{
    enum Page { Menu, Play, Pause, Reset }
    Page page;
    RunSave run;
    Battle B => run.Game;
    string file, hint = "", error = "";
    float delay, pulse;
    AudioSource sound;
    AudioClip note;
    GUIStyle font;
    const string Ink="152326", Panel="293D3F", Mint="6FE0B7", White="FFF0CD",
        Coral="FF8360", Gold="FFC857", Muted="B0C8BC";
    readonly string[] verbs={"Вверх","Вниз","Влево","Вправо","Удар","Кофе","Булка","Ждать","Нужда","Конфуз"};
    bool help, map;
    int prev, zone;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch() { new GameObject("Campus Tactics").AddComponent<Campus>(); }

    void Awake()
    {
#if !UNITY_EDITOR
        Screen.fullScreenMode=FullScreenMode.FullScreenWindow;
        Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
#endif
        file = Path.Combine(Application.persistentDataPath,"five3.save");
        sound = gameObject.AddComponent<AudioSource>();
        note = AudioClip.Create("Bell",7200,1,48000,false);
        var samples = new float[7200];
        for (int i=0;i<samples.Length;i++)
            samples[i] = .13f * Mathf.Sin(i * .0576f) * Mathf.Pow(1-i/7200f,2);
        note.SetData(samples,0);
    }

    void Play(float pitch) { sound.pitch=pitch; sound.PlayOneShot(note); }
    void Save()
    {
        if (run == null) return;
        try { run.Write(file); error=""; }
        catch (System.Exception) { error="Не удалось сохранить игру. Проверь место на диске."; }
    }

    void Continue()
    {
        try { run=RunSave.Read(file); error=""; }
        catch (System.Exception) {
            try { run=RunSave.Read(file+".bak"); error="Загружена резервная копия."; }
            catch (System.Exception) { error="Сохранение повреждено. Новая игра начнётся только по твоему выбору."; return; }
        }
        seen.Clear();
        for(int i=0;i<B.Map.Length;i++) if(B.Map[i].Visited) seen.Add(i);
        OpenGame();
    }

    void OpenGame() { page=Page.Play; scene=-1; effectTime=-5; help=map=false; pulse=0; hint=""; delay=.55f; Play(1.5f); }
    void NewGame() { run=new RunSave(Random.Range(0,256)); Save(); OpenGame(); seen.Clear(); Cut(0); }
    void OnApplicationQuit() { Save(); }
    void OnApplicationFocus(bool focus)
    {
        if (!focus && page==Page.Play && scene<0 && !B.End) { page=Page.Pause; Save(); }
    }

    void Send(int code)
    {
        int hp=B.Hp.Current;
        string info=B.Info;
        if(code==Battle.Next) BeforeTick();
        if(code==Battle.Go) actionText="Выполняем план…";
        prev=B.Hero; zone=B.Zone;
        if (!run.Send(code)) {
            hint=B.Reason(code);
            if(hint=="") hint="Не хватает энергии. Отмени действие.";
            Play(.5f);
            return;
        }
        hint="";
        pulse=.2f;
        delay=code==Battle.Go?.22f:.69f;
        if(code==Battle.Next) {
            AfterTick(hp,info);
            if(B.Won) Cut(9);
            else if(zone!=B.Zone && !B.End) Cut(B.Zone);
        } else Play(code==Battle.Go?1.6f:1.12f);
        Save();
    }

    void Update()
    {
        if (scene>=0 || page!=Page.Play || help || map || B.End) return;
        pulse=Mathf.Max(0,pulse-Time.unscaledDeltaTime);
        delay-=Time.unscaledDeltaTime;
        if (B.Tick>0 && delay<=0) Send(Battle.Next);
    }

    static Color C(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex,out var c);
        return QualitySettings.activeColorSpace==ColorSpace.Linear ? c.linear : c;
    }
    void Box(float x,float y,float w,float h,string color)
    {
        GUI.color=C(color);
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void Text(float x,float y,float w,string value,int size=18,string color=White,bool center=false)
    {
        font.fontSize=size;
        font.fontStyle=size>=20 ? FontStyle.Bold : FontStyle.Normal;
        font.alignment=center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        font.normal.textColor=C(color);
        GUI.Label(new Rect(x,y,w,size+14),value,font);
    }
    bool Button(int x,int y,int w,string label,string color=Panel)
    {
        var rect=new Rect(x,y,w,48);
        bool hover=rect.Contains(Event.current.mousePosition);
        Box(x,y+4,w,48,"090E1C");
        Box(x,y,w,48,hover ? White : color);
        Text(x,y+8,w,label,18,hover || color!=Panel ? Ink : White,true);
        return GUI.Button(rect,"",GUIStyle.none);
    }

    void OnGUI()
    {
        if(font==null) font=new GUIStyle(GUI.skin.label);
        float s=Mathf.Min(Screen.width/1280f,Screen.height/850f);
        Box(0,0,Screen.width,Screen.height,Ink);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)/2,(Screen.height-850*s)/2,0),Quaternion.identity,Vector3.one*s);
        var ev=Event.current;
        if(ev.type==EventType.KeyDown && ev.keyCode==KeyCode.Escape) {
            if(scene>=0) scene=-1;
            else if(map) map=false;
            else if(help) help=false;
            else if(page==Page.Play && !B.End) { page=Page.Pause; Save(); }
            else if(page==Page.Pause) OpenGame();
            else page=Page.Menu;
            ev.Use();
        }
        if(scene>=0) Dialogue();
        else if(map) Overview();
        else if(help) Guide();
        else if(page==Page.Play && !B.End) Board();
        else Menu();
        Text(0,813,1280,error,16,Coral,true);
    }

    void Guide()
    {
        Text(150,60,990,"Шпаргалка первокурсника",42,Gold);
        string[] lines={
            "Ты в зелёной кепке. Дойди до аудитории 404 и победи фурри-босса.",
            "Нажми на соседнюю клетку для шага или на врага для удара по нему.",
            "Шаг стоит 1, удар — 2. Удар срабатывает рядом по стороне и снимает 2 HP.",
            "Планируй до трёх действий. Пустой слот — ожидание. Ты ходишь первым.",
            "Красные цифры показывают такт угрозы. Сойди с метки до удара.",
            "Квадробер меняет путь. Подставь его под рывок самоката или дай булку.",
            "За раунд уходит 5 секунд. Размышлять можно сколько угодно.",
            "Встань на предмет, чтобы подобрать. Выход справа завершает раунд.",
            "С кофе доступен один удар за раунд. Выпей его или доставь на кафедру.",
            "WC снижает нужду. При 100 первый слот займёт конфуз. Лужа крадёт ход.",
            "Выйти назад можно через левую дверь. Обязателен только бой с боссом."
        };
        for(int i=0;i<lines.Length;i++) Text(150,150+48*i,1030,lines[i],20);
        if(Button(150,720,290,"Всё понятно",Mint)) help=false;
    }

    void Menu()
    {
        bool end=page==Page.Play;
        string title=end ? B.Won ? "Зачёт получен!" : B.Seconds<=0 ? "Звонок прозвенел" : "В медпункте" :
            page==Page.Pause ? "Перемена" : page==Page.Reset ? "Начать заново?" : "Пять минут до пары";
        GUI.DrawTexture(new Rect(46,42,1188,225),PixelArt.Hallway(0));
        Box(468,89,344,53,Ink);
        Text(468,94,344,"ВУЗ   •   КОРПУС Б",26,Gold,true);
        for(int i=0;i<7;i++) {
            int id=new[]{4,1,0,6,2,5,3}[i];
            GUI.DrawTexture(new Rect(102+i*158,190+5*Mathf.Sin(Time.unscaledTime*2+i),120,120),PixelArt.Actor(id));
        }
        Text(0,332,1280,title,62,White,true);
        Text(0,456,1280,"АУДИТОРИЯ 404    /    СЮЖЕТНЫЙ РЕЖИМ",16,Mint,true);
        string sub=end ? B.Won ? $"Поручения   {B.Score}/3     •     В запасе {B.Seconds} с     •     Раундов {B.Round}" :
            "Попробуй обойти врагов и сэкономить время на проходной." :
            page==Page.Reset ? "Предыдущее прохождение будет заменено." :
            page==Page.Pause ? "Игра на паузе. План сохранён." : "09:55  /  Кофе в руке. Пропуск в гардеробе. Экзамен на другом конце вуза.";
        Text(0,418,1280,sub,21,Muted,true);
        if(page==Page.Menu) {
            bool saved=File.Exists(file)||File.Exists(file+".bak");
            if(saved && Button(450,503,380,"Продолжить",Mint)) Continue();
            if(Button(450,saved?569:503,380,"Новая игра",saved?Panel:Gold)) {
                if(saved) page=Page.Reset; else NewGame();
            }
            if(Button(450,635,380,"Как играть")) help=true;
            if(Button(450,701,380,"Выйти")) {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        } else if(page==Page.Reset) {
            if(Button(450,503,380,"Начать заново",Coral)) NewGame();
            if(Button(450,569,380,"Назад")) page=Page.Menu;
        } else {
            if(page==Page.Pause) {
                if(Button(450,503,380,"Продолжить",Mint)) OpenGame();
            } else if(Button(450,503,380,"Сыграть снова",Gold)) NewGame();
            if(Button(450,569,380,"В меню")) { Save(); if(error=="") page=Page.Menu; }
        }
    }

    void Furniture(int x,int y,char tile)
    {
        switch(tile) {
            case '#':
                Box(x+3,y,66,69,"302D29"); Box(x+5,y,62,61,"536663");
                Box(x+5,y,62,9,"91A498"); Box(x+34,y+9,2,52,"283735");
                for(int i=0;i<3;i++) {
                    Box(x+12,y+15+i*5,15,2,Ink); Box(x+42,y+15+i*5,15,2,Ink);
                }
                Box(x+27,y+36,4,8,Gold); Box(x+40,y+36,4,8,Gold);
                break;
            case 'b':
                Box(x+4,y+25,64,36,"382C2A");
                for(int i=0;i<3;i++) Box(x+4,y+14+12*i,64,10,"A2603F");
                Box(x+8,y+52,6,13,Ink); Box(x+58,y+52,6,13,Ink);
                break;
            case 'p':
                Box(x+22,y+39,28,24,"874933"); Box(x+18,y+39,36,7,"C87C4C");
                Box(x+33,y+6,6,34,"284633");
                for(int i=0;i<3;i++) {
                    Box(x+10+4*i,y+10+i*9,18,8,"39613F"); Box(x+38,y+6+i*10,19,9,"759441");
                }
                break;
            case '~':
                Box(x+7,y+30,57,19,"49828B"); Box(x+17,y+24,33,29,"49828B");
                Box(x+20,y+29,17,3,"B6E7E1"); Box(x+42,y+42,13,3,White);
                break;
            case '.': break;
            default:
                string label=tile=='E' ? ">>" : tile=='>' ? "<<" : tile=='T' ? "WC" :
                    tile=='P' ? "ID" : tile=='F' ? "ЕДА" : tile=='W' ? "ВОДА" : tile=='L' ? "Т.1" : tile=='D' ? "Д" : "З";
                Box(x+7,y+10,58,56,Ink);
                Box(x+9,y+10,54,49,tile=='E'?Mint:tile=='>'?Muted:Gold);
                Text(x+9,y+16,54,label,20,Ink,true);
                break;
        }
    }
    string Tip(char t)
    {
        switch(t) {
            case 'P': return "Пропуск • сэкономит 30 секунд";
            case 'F': return "Обед • +4 HP и булочка";
            case 'W': return "Кулер • +2 HP и вода";
            case 'L': return "Книга • отнести на кафедру к З";
            case 'D': return "Доставка кофе • +30 секунд";
            case 'Z': return "Вернуть книгу • +25 секунд и +3 HP";
            case 'T': return "Туалет • нужда −50";
            case '~': return "Лужа • следующее действие пропадёт";
            case 'E': return B.Zone==8 ? "Вход в аудиторию" : "Дальше • "+B.Map[B.Zone+1].Name;
            case '>': return B.Zone==0 ? "Главный вход" : "Назад • "+B.Map[B.Zone-1].Name;
            default: return "";
        }
    }

    void Overview()
    {
        Text(52,24,1140,"План корпуса Б    /    404",35,Gold);
        Text(52,78,1150,"Маршрут идёт по номерам. Дверь справа ведёт вперёд, слева — назад.",19);
        string[] landmarks={"ID   Пропуск","Турникет","Кулер","Обед и булка","Т.1   Книга","Мокрый пол","Д   Кофе     З   Книга","Буфет","Экзамен"};
        for(int i=0;i<9;i++) {
            int x=52+i%3*396,y=136+i/3*202;
            var hall=B.Map[i];
            Box(x,y,384,190,i==B.Zone?"375D54":Panel);
            Text(x+12,y+6,366,$"0{i+1}   {hall.Name}",20,i==B.Zone?Mint:White);
            Text(x+181,y+66,200,landmarks[i],16,Gold);
            Text(x+181,y+104,200,i==B.Zone?"ТЫ ЗДЕСЬ":hall.Visited?"Пройдено":"Впереди",16,Muted);
            for(int n=0;n<77;n++) {
                char tile=hall.Tile(n);
                string tint=hall.Blocked(n)?Ink:tile=='.'?"80978C":tile=='~'?"5489B3":Gold;
                if(i==B.Zone && B.Hero==n) tint=Mint;
                else if(hall.At(n)!=null) tint=Coral;
                Box(x+13+n%11*14,y+53+n/11*16,12,14,tint);
            }
        }
        if(Button(52,758,300,"Вернуться",Mint)) map=false;
    }

    void Board()
    {
        int click=-1;
        string tip="";
        int goal=Goal();
        int guide=B.Tick==0 && B.Plan.Actions.Count<3 ? Suggest(goal) : -1;
        float beat=.5f+.5f*Mathf.Sin(Time.unscaledTime*5);
        float age=Time.unscaledTime-effectTime;
        Text(30,14,650,$"0{B.Zone+1}   /   {B.Room.Name}",34);
        Text(660,16,170,$"{B.Seconds/60:00}:{B.Seconds%60:00}",34,B.Seconds<60?Coral:Gold,true);
        for(int i=0;i<9;i++) Box(30+88*i,76,84,6,i==B.Zone?Gold:B.Map[i].Visited?Mint:Panel);
        GUI.DrawTexture(new Rect(30,94,792,150),PixelArt.Hallway(B.Zone));
        Box(291,128,270,38,Ink);
        Text(291,132,270,B.Room.Sign,17,Gold,true);
        Box(30,198,792,46,Ink);
        Text(44,203,766,"ЦЕЛЬ     "+Objective(goal),20,Gold);
        var danger=new string[77];
        foreach(var e in B.Room.Actors)
            foreach(int n in B.Danger(e)) danger[n]+=e.Strike+" ";
        var path=B.Path().ToList();
        for(int i=0;i<77;i++) {
            int x=30+i%11*72,y=244+i/11*72;
            var rect=new Rect(x,y,72,72);
            bool hover=rect.Contains(Event.current.mousePosition);
            bool planned=B.Tick==0 && path.Contains(i);
            bool legal=B.Tick==0 && B.Plan.Actions.Count<3 && B.CanReach(i) && B.Reason(i)=="" &&
                B.Plan.EnergyUsed+(B.Room.At(i)==null?1:2)<=B.Plan.EnergyLimit;
            Box(x,y,71,71,hover?White:legal||planned?Mint:danger[i]!=null?Coral:"685F53");
            string floor=B.Zone==3?"BC9069":B.Zone==8?"988475":"AA9E82";
            Box(x+3,y+3,65,65,danger[i]!=null?"954A40":planned?"457964":i%2==0?floor:"887F6D");
            if(i%5==0) Box(x+12,y+49,9,3,"756953");
            char tile=B.Room.Tile(i);
            Furniture(x,y,tile);
            if(legal) {
                Box(x+25,y+53,21,10,Ink);
                Box(x+28,y+56,15,4,Mint);
            }
            if(i==goal || (legal && i==guide)) {
                int pad=3+(int)(beat*3);
                for(int j=0;j<2;j++) {
                    Box(x+pad,y+(j==0?pad:68-pad),71-2*pad,4,Gold);
                    Box(x+(j==0?pad:68-pad),y+pad,4,71-2*pad,Gold);
                }
            }
            var foe=B.Room.At(i);
            if(foe!=null) {
                float slide=previous.TryGetValue(foe,out int from)?Mathf.Clamp01(1-age*3):0;
                float fx=x+72*(from%11-i%11)*slide;
                float fy=y+72*(from/11-i/11)*slide-3*beat-10*Mathf.Sin(slide*Mathf.PI);
                Box(fx+9,fy+58,54,9,"443731");
                GUI.DrawTexture(new Rect(fx+2,fy-4,68,68),PixelArt.Actor((int)foe.Type));
                Box(fx+9,fy+64,54,5,Ink);
                Box(fx+9,fy+64,54f*foe.Hp.Current/foe.Hp.Maximum,5,Coral);
            }
            if(danger[i]!=null) {
                Box(x,y,36,21,Ink);
                Text(x+3,y-4,42,danger[i],15,Coral);
            }
            if(planned) {
                int slot=Enumerable.Range(0,B.Plan.Actions.Count).First(k=>(int)B.Plan.Actions[k]<4 && B.TargetAt(k)==i);
                Box(x+22,y+20,29,32,Ink);
                Text(x+22,y+17,29,(slot+1).ToString(),21,Mint,true);
            }
            if(hover) tip=foe!=null ? foe.Name+"   /   "+Threat(foe)+"   /   "+(legal?"Удар −2 HP":"Подойди по стороне") : Tip(tile);
            if(hover && legal && tip=="") tip="Шаг на эту клетку   •   1 энергия";
            if(B.Tick==0 && GUI.Button(rect,"",GUIStyle.none)) click=i;
        }
        float t=zone==B.Zone ? pulse*5 : 0;
        float hx=30+72*Mathf.Lerp(B.Hero%11,prev%11,t);
        float hy=244+72*Mathf.Lerp(B.Hero/11,prev/11,t);
        Box(hx+8,hy+57,56,9,"3A3532");
        GUI.DrawTexture(new Rect(hx+2,hy-2-7*Mathf.Sin(t*Mathf.PI),68,68),PixelArt.Actor(6));
        if(B.Cup) { Box(hx+53,hy+37,11,15,White); Box(hx+51,hy+35,15,4,Ink); Box(hx+53,hy+41,11,6,"A95830"); }
        Effects();
        string tutorial=B.Round==1 && B.Plan.Actions.SequenceEqual(new[]{ActionKind.MoveUp,ActionKind.MoveUp,ActionKind.MoveRight}.Take(B.Plan.Actions.Count)) ? new[]{"Ты в зелёной кепке. Нажми на клетку в жёлтой рамке прямо над собой.","Теперь ещё на одну клетку вверх.","Нажми вправо на ID, чтобы забрать пропуск.","Справа нажми «Выполнить план»."}[B.Plan.Actions.Count] :
            "Зелёная метка — можно идти. Жёлтая рамка — путь к цели. Красная цифра — такт атаки.";
        Text(30,758,803,B.Tick>0?actionText:tip!=""?tip:tutorial,17,White);
        Text(30,789,803,B.Talk,18,Gold);

        if(Button(852,23,110,"Карта")) { map=true; return; }
        if(Button(972,23,120,"Правила")) { help=true; return; }
        if(Button(1102,23,146,"Пауза   Esc")) { page=Page.Pause; Save(); return; }
        Text(852,98,396,$"Здоровье   {B.Hp.Current}/10       Раунд {B.Round}",22,Mint);
        for(int i=0;i<10;i++) Box(852+40*i,145,35,9,i<B.Hp.Current?Mint:Panel);
        Text(852,168,396,$"Еда {B.Needs.Food}    Вода {B.Needs.Water}    Нужда {B.Needs.Bladder}",17,Muted);
        Text(852,211,396,$"ПОРУЧЕНИЯ     {B.Score}/3",16,Gold);
        Text(852,241,396,(B.Pass?"Пропуск есть":"Нет пропуска")+"   /   "+(B.Lunch?"С булкой":"Без булки"),18);
        Text(852,273,396,(B.Delivered?"Кофе доставлен":B.Cup?"Кофе в руке":"Кофе выпит")+"   /   "+(B.Credit?"Книга сдана":B.Book?"Книга с собой":"Нет книги"),17);
        int row=315;
        foreach(var e in B.Room.Actors.Where(a=>a.Hp.IsAlive)) {
            string attack=Threat(e);
            Text(852,row,401,$"{e.Name}   {e.Hp.Current} HP   {attack}",16,Coral);
            row+=31;
        }
        Text(852,388,405,B.Tick==0 ? $"План   {B.Plan.EnergyUsed}/{B.Plan.EnergyLimit} энергии" : "Такт "+B.Tick+" из 3",23);
        for(int i=0;i<3;i++) {
            Box(852+i*134,435,126,58,B.Tick==i+1?Mint:Panel);
            Text(852+i*134,447,126,i<B.Plan.Actions.Count?verbs[(int)B.Plan.Actions[i]]:"—",17,B.Tick==i+1?Ink:White,true);
        }
        string notice=B.Info;
        if(B.Tick==0 && B.Plan.Actions.Count==3) notice="Три действия готовы. Выполни план.";
        if(B.Tick==0 && B.Plan.Actions.Count==0 && B.Zone==1) notice="Выйди из красной зоны до такта 3.";
        if(B.Slipping) notice="Скользко! Следующий такт пропадёт.";
        if(B.Needs.EmbarrassmentPending) notice="Конфуз! Первый такт занят.";
        Text(852,504,412,hint!=""?hint:age<1.1f?result:notice,17,hint!=""?Coral:Gold);
        if(B.Tick>0) return;
        if(B.Cup && Button(852,550,192,"Выпить кофе")) click=Battle.Coffee;
        if(B.Lunch && B.Room.Actors.Any(e=>e.Type==Kind.Fox && e.Hp.IsAlive) && Button(1056,550,192,"Дать булку")) click=Battle.Bun;
        if(Button(852,614,192,"Ждать   0")) click=Battle.Skip;
        if(Button(1056,614,192,"Нужда   1")) click=Battle.Toilet;
        if(Button(852,678,396,"Отменить действие")) click=Battle.Undo;
        if(Button(852,742,396,B.Plan.Actions.Count==0?"Пропустить раунд    −5 с":"Выполнить план    −5 с",Mint)) click=Battle.Go;
        if(click>=0) Send(click);
    }
}
