namespace Platformer;

public sealed record Input(bool Left = false, bool Right = false, bool Jump = false, bool Restart = false, bool Dash = false, bool Retry = false);
public sealed record Block(double X, double Y, double W, double H);
public enum PickupKind { Shard, Heart, Star }
public sealed class Pickup(double x, double y, PickupKind kind)
{
    public double X { get; } = x;
    public double Y { get; } = y;
    public PickupKind Kind { get; } = kind;
    public bool Taken { get; internal set; }
}
public sealed class Coin(double x, double y)
{
    public double X { get; } = x;
    public double Y { get; } = y;
    public bool Taken { get; internal set; }
}
public enum EnemyKind { Slime, Armored, Flying }
public sealed class Enemy
{
    private readonly double baseY;
    private double phase;
    private int direction = 1;
    private int health;
    public double X { get; private set; }
    public double Y { get; private set; }
    public double Min { get; }
    public double Max { get; }
    public EnemyKind Kind { get; }
    public int Health => health;
    public bool Alive => health > 0;

    public Enemy(double x, double y, double min, double max, EnemyKind kind = EnemyKind.Slime)
    {
        ValidateRange(x, min, max);
        X = x;
        Y = baseY = y;
        Min = min;
        Max = max;
        Kind = kind;
        health = kind == EnemyKind.Armored ? 2 : 1;
    }

    public void Advance()
    {
        if (!Alive) return;
        X = Math.Clamp(X + direction * (Kind == EnemyKind.Flying ? 2.1 : Kind == EnemyKind.Armored ? 0.8 : 1.25), Min, Max);
        if (X <= Min || X >= Max) direction *= -1;
        if (Kind == EnemyKind.Flying) { phase += 0.065; Y = baseY + Math.Sin(phase) * 26; }
    }

    public void Stomp()
    {
        if (Alive) health--;
    }

    private static void ValidateRange(double x, double min, double max)
    {
        if (min > max || x < min || x > max) throw new ArgumentOutOfRangeException(nameof(x));
    }
}
public sealed class GameState
{
    public int Level { get; internal set; }
    public string Title { get; internal set; } = "";
    public string Story { get; internal set; } = "";
    public string Theme { get; internal set; } = "forest";
    public double X { get; internal set; }
    public double Y { get; internal set; }
    public int Health { get; internal set; }
    public int Score { get; internal set; }
    public bool Won { get; internal set; }
    public bool Lost { get; internal set; }
    public bool Grounded { get; internal set; }
    public int Invincible { get; internal set; }
    public int DashCooldown { get; internal set; }
    public bool HasShard { get; internal set; }
    public double ExitX { get; internal set; }
    public List<Block> Platforms { get; internal set; } = new();
    public List<Coin> Coins { get; internal set; } = new();
    public List<Enemy> Enemies { get; internal set; } = new();
    public List<Pickup> Pickups { get; internal set; } = new();
    public List<Block> Hazards { get; internal set; } = new();
}
public sealed class PlatformGame
{
    private const double Width = 30;
    private const double Height = 42;
    private double velocityX;
    private double velocityY;
    private bool jumpHeld;
    private bool dashHeld;
    private int jumps;
    private int dashFrames;
    private int facing = 1;
    public GameState State { get; private set; } = new();

    public PlatformGame(int startingLevel = 1)
    {
        if (startingLevel < 1 || startingLevel > 10) throw new ArgumentOutOfRangeException(nameof(startingLevel));
        State.Health = 3;
        LoadLevel(startingLevel);
    }

    public void Step(Input input)
    {
        if (input.Restart) { Reset(); return; }
        if (input.Retry && State.Lost) { State.Health = 3; State.Lost = false; LoadLevel(State.Level); return; }
        if (State.Won || State.Lost) return;
        velocityX = input.Left == input.Right ? 0 : input.Left ? -4.2 : 4.2;
        if (velocityX != 0) facing = velocityX > 0 ? 1 : -1;
        if (input.Jump && !jumpHeld && jumps < 2) { velocityY = jumps == 0 ? -12 : -10.8; jumps++; State.Grounded = false; }
        jumpHeld = input.Jump;
        if (input.Dash && !dashHeld && State.DashCooldown == 0) { dashFrames = 9; State.DashCooldown = 90; }
        dashHeld = input.Dash;
        if (dashFrames > 0) { velocityX = facing * 9; dashFrames--; }
        if (State.DashCooldown > 0) State.DashCooldown--;
        velocityY = Math.Min(velocityY + 0.55, 13);
        State.X = Math.Clamp(State.X + velocityX, 0, 2300);
        double previousBottom = State.Y + Height;
        State.Y += velocityY;
        State.Grounded = false;
        foreach (var block in State.Platforms)
        {
            if (velocityY >= 0 && State.X + Width > block.X && State.X < block.X + block.W && previousBottom <= block.Y && State.Y + Height >= block.Y)
            {
                State.Y = block.Y - Height;
                velocityY = 0;
                State.Grounded = true;
                jumps = 0;
            }
        }
        if (State.Invincible > 0) State.Invincible--;
        foreach (var coin in State.Coins)
            if (!coin.Taken && Touches(coin.X - 10, coin.Y - 10, 20, 20)) { coin.Taken = true; State.Score += 10; }
        foreach (var item in State.Pickups)
        {
            if (item.Taken || !Touches(item.X - 12, item.Y - 12, 24, 24)) continue;
            if (item.Kind == PickupKind.Heart && State.Health >= 3) continue;
            item.Taken = true;
            if (item.Kind == PickupKind.Shard) State.HasShard = true;
            if (item.Kind == PickupKind.Heart) State.Health = Math.Min(3, State.Health + 1);
            if (item.Kind == PickupKind.Star) { State.Score += 100; State.Invincible = 240; }
        }
        foreach (var hazard in State.Hazards)
            if (Touches(hazard.X, hazard.Y, hazard.W, hazard.H)) Hurt();
        foreach (var enemy in State.Enemies)
        {
            if (!enemy.Alive) continue;
            enemy.Advance();
            if (!Touches(enemy.X, enemy.Y, 34, 30)) continue;
            if (velocityY > 0 && previousBottom <= enemy.Y + 12)
            {
                enemy.Stomp();
                velocityY = -8;
                if (!enemy.Alive) State.Score += 25;
            }
            else if (State.Invincible == 0) Hurt();
        }
        if (State.Y > 650) { Hurt(); State.X = 50; State.Y = 430; velocityY = 0; jumps = 0; }
        if (State.HasShard && State.X >= State.ExitX && State.Y > 350)
        {
            if (State.Level == 10) State.Won = true;
            else LoadLevel(State.Level + 1);
        }
    }

    private bool Touches(double x, double y, double w, double h) => State.X < x + w && State.X + Width > x && State.Y < y + h && State.Y + Height > y;
    private void Hurt()
    {
        if (State.Invincible > 0) return;
        State.Health = Math.Max(0, State.Health - 1);
        State.Invincible = 60;
        if (State.Health == 0) State.Lost = true;
    }
    private void Reset()
    {
        State = new GameState { Health = 3 };
        jumpHeld = dashHeld = false;
        LoadLevel(1);
    }
    private void LoadLevel(int level)
    {
        State.Level = level;
        var chapters = new (string Title, string Story, string Theme)[] {
            ("Опушка", "Ночная тень разбила Сердце леса. Собери его осколки и верни свет.", "forest"),
            ("Туманный бор", "Следы тени ведут через лес. Лесные птицы охраняют тропу.", "mist"),
            ("Заброшенные шахты", "Под землёй спрятан ещё один осколок. Берегись стражей.", "cave"),
            ("Река и мосты", "Старые мосты разрушены. Двойной прыжок поможет перебраться.", "river"),
            ("Золотые холмы", "Ветер принёс весть: тень направилась к древней башне.", "sunset"),
            ("Морозный перевал", "На севере холодно, но свет осколков показывает путь.", "snow"),
            ("Грибные пещеры", "Светящиеся грибы растут там, где спрятана следующая часть сердца.", "cave"),
            ("Небесные острова", "До башни остался путь по островам над облаками.", "sky"),
            ("Тень башни", "Стражи преграждают путь. Остался последний подъём.", "night"),
            ("Сердце леса", "Найди последний осколок и верни лесу свет.", "final")
        };
        var chapter = chapters[level - 1];
        State.Title = chapter.Title;
        State.Story = chapter.Story;
        State.Theme = chapter.Theme;
        State.X = 50;
        State.Y = 400;
        State.Grounded = false;
        State.Invincible = 0;
        State.DashCooldown = 0;
        State.HasShard = false;
        jumps = dashFrames = 0;
        jumpHeld = dashHeld = false;
        velocityX = velocityY = 0;
        State.ExitX = 2200;
        int firstGap = 340 + level * 9;
        int secondGap = 850 + (level % 4) * 35;
        int thirdGap = 1450 + (level % 3) * 40;
        int gapWidth = 80 + (level % 4) * 10;
        State.Platforms = new List<Block> {
            new(0, 520, firstGap, 80), new(firstGap + gapWidth, 520, secondGap - firstGap - gapWidth, 80),
            new(secondGap + gapWidth, 520, thirdGap - secondGap - gapWidth, 80), new(thirdGap + gapWidth, 520, 2340 - thirdGap - gapWidth, 80),
            new(210 + level * 8, 420 - (level % 3) * 14, 125, 20), new(610, 410 - (level % 4) * 13, 130, 20),
            new(830, 330 + (level % 3) * 18, 110, 20), new(1130, 405 - (level % 2) * 25, 130, 20),
            new(1390, 320 + (level % 4) * 20, 120, 20), new(1760, 405 - (level % 3) * 18, 125, 20), new(1990, 345, 120, 20)
        };
        State.Coins = new List<Coin> { new(270 + level * 8,370 - (level % 3) * 14), new(650,365 - (level % 4) * 13), new(880,295 + (level % 3) * 18), new(1185,365 - (level % 2) * 25), new(1450,285 + (level % 4) * 20), new(1820,365 - (level % 3) * 18), new(2040,310) };
        State.Pickups = new List<Pickup> { new(1080, 490, PickupKind.Shard), new(680, 485, PickupKind.Heart), new(2050, 310, PickupKind.Star) };
        State.Hazards = new List<Block>();
        if (level >= 3) State.Hazards.Add(new Block(760, 502, 46, 18));
        if (level >= 6) State.Hazards.Add(new Block(1690, 502, 46, 18));
        State.Enemies = new List<Enemy> { new(600,490,firstGap + gapWidth + 10,secondGap - 45), new(1220,490,secondGap + gapWidth + 15,thirdGap - 45,EnemyKind.Armored), new(1850,490,thirdGap + gapWidth + 10,2100), new(1650,430,thirdGap + gapWidth + 5,1900,EnemyKind.Flying) };
        if (level >= 4) State.Enemies.Add(new Enemy(1920, 430, 1800, 2100, EnemyKind.Flying));
        if (level >= 7) State.Enemies.Add(new Enemy(2100, 490, 2020, 2170, EnemyKind.Armored));
    }
}
