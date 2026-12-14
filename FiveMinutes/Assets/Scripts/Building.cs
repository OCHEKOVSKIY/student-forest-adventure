using System.Collections.Generic;
using System.Linq;
using static Kind;

public class Hall
{
    public string Name { get; }
    public string Sign { get; }
    public string Layout { get; }
    public List<Enemy> Actors { get; } = new List<Enemy>();
    public bool Visited;
    public bool Settled;
    public HashSet<int> Taken = new HashSet<int>();
    public Hall(string name,string sign,string layout,params Enemy[] actors)
    {
        Name=name;
        Sign=sign;
        Layout=layout.Replace("/","");
        Actors.AddRange(actors);
    }
    public char Tile(int cell) => Taken.Contains(cell) ? '.' : Layout[cell];
    public bool Blocked(int cell) => "#pb".Contains(Tile(cell).ToString());
    public Enemy At(int cell) => Actors.Find(e=>e.Hp.IsAlive && e.Cell==cell);
}

public static class Building
{
    public static Hall[] Create(int seed)
    {
        return new[] {
            new Hall("Вестибюль","ГАРДЕРОБ   •   01",
                "p...#....bp/.P..#....../.##...bbb../>...#.....E/....#..p.../.bb....#.../p...T..#..p"),
            new Hall("Проходная","ПРИГОТОВЬТЕ ПРОПУСК",
                "p...#...#../.T..#...#../.........../>.........E/..bb#...#../....#...#../p...#.p.#.p",new Enemy(Monitor,40)),
            new Hall("Галерея","КОРПУС Б   →   СТОЛОВАЯ",
                "p..b....p../...b..#..../......#.b../>.........E/.bb..~..#../.....W..#../p..#......p",new Enemy(Kind.Rider,37),new Enemy(Fox,27)),
            new Hall("Столовая","КОМПЛЕКС   89 ₽",
                "p..#..#...p/.F.#..#..W./...b..b..../>...~.....E/.bb....bb../....##...../p...##.T..p",new Enemy(Cleaner,38)),
            new Hall("Библиотека","ТИШЕ!   ИДЁТ СЕССИЯ",
                "##...##...p/....L....../.###..###../>....#....E/...#.#..#../.#...#..#../p..T......p",new Enemy(Tarot,18),new Enemy(Monitor,41)),
            new Hall("Переход","РЕМОНТ С 1987 ГОДА",
                "p...#...#../.b..#.~..../....#...bb./>..~...#..E/.##....#.../.....#...T./p....#...bp",new Enemy(Kind.Rider,39),new Enemy(Cleaner,25)),
            new Hall("Кафедра","КАФЕДРА   •   314",
                "p..#...#..p/.D.#.Z.#.../.........../>....b....E/.bb....bb../....#....../p.W.#.T...p",new Enemy(Fox,37),new Enemy(Tarot,40)),
            new Hall("Рекреация","СЕГОДНЯ   •   ЭКЗАМЕН",
                "p...#....bp/.T..#..F.../..b...###../>...~.....E/.##...b..../....#...#../p...#...#.p",new Enemy(Monitor,38),new Enemy(Kind.Rider,41)),
            new Hall("Аудитория 404","ИДЁТ ЭКЗАМЕН",
                "p....#....p/.bb....bb../....~....../>.........E/.bb....bb../...W......./p....T....p",new Enemy(Boss,40),new Enemy(Fox,29))
        };
    }
}
