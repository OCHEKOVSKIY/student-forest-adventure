namespace Platformer;

public sealed record Input(bool Left = false, bool Right = false, bool Jump = false, bool Restart = false);
public sealed record Block(double X, double Y, double W, double H);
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
    public double X { get; internal set; }
    public double Y { get; internal set; }
    public int Health { get; internal set; }
    public int Score { get; internal set; }
    public bool Won { get; internal set; }
    public bool Lost { get; internal set; }
    public bool Grounded { get; internal set; }
    public int Invincible { get; internal set; }
    public double ExitX { get; internal set; }
    public List<Block> Platforms { get; internal set; } = new();
    public List<Coin> Coins { get; internal set; } = new();
    public List<Enemy> Enemies { get; internal set; } = new();
}
public sealed class PlatformGame
{
    private const double Width = 30;
    private const double Height = 42;
    private double velocityX;
    private double velocityY;
    private bool jumpHeld;
    public GameState State { get; private set; } = new();

    public PlatformGame() => Reset();

    public void Step(Input input)
    {
        if (input.Restart) { Reset(); return; }
        if (State.Won || State.Lost) return;
        velocityX = input.Left == input.Right ? 0 : input.Left ? -4.2 : 4.2;
        if (input.Jump && !jumpHeld && State.Grounded) { velocityY = -12; State.Grounded = false; }
        jumpHeld = input.Jump;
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
            }
        }
        if (State.Invincible > 0) State.Invincible--;
        foreach (var coin in State.Coins)
            if (!coin.Taken && Touches(coin.X - 10, coin.Y - 10, 20, 20)) { coin.Taken = true; State.Score += 10; }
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
        if (State.Y > 650) { Hurt(); State.X = 50; State.Y = 430; velocityY = 0; }
        if (State.X >= State.ExitX && State.Y > 350)
        {
            if (State.Level == 3) State.Won = true;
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
        jumpHeld = false;
        LoadLevel(1);
    }
    private void LoadLevel(int level)
    {
        State.Level = level;
        State.X = 50;
        State.Y = 400;
        State.Grounded = false;
        State.Invincible = 0;
        velocityX = velocityY = 0;
        State.ExitX = 2200;
        State.Platforms = new List<Block> {
            new(0, 520, 430, 80), new(520, 520, 420, 80), new(1030, 520, 450, 80), new(1580, 520, 760, 80),
            new(250, 420, 125, 20), new(600, 420, 120, 20), new(800, 350, 120, 20),
            new(1150, 405, 130, 20), new(1370, 345, 125, 20), new(1740, 410, 120, 20), new(1950, 350, 130, 20)
        };
        State.Coins = new List<Coin> { new(310,385), new(550,485), new(660,385), new(860,315), new(1200,370), new(1430,310), new(1800,375), new(2000,315), new(2140,480) };
        State.Enemies = new List<Enemy> { new(600,490,560,850), new(1200,490,1080,1400,EnemyKind.Armored), new(1800,490,1640,2040), new(1450,430,1350,1550,EnemyKind.Flying) };
        if (level >= 2)
        {
            State.Platforms.Add(new Block(485, 375, 75, 18));
            State.Coins.Add(new Coin(522, 340));
            State.Enemies.Add(new Enemy(820, 320, 805, 885));
            State.Enemies.Add(new Enemy(1880, 430, 1750, 2050, EnemyKind.Flying));
        }
        if (level >= 3)
        {
            State.Platforms.Add(new Block(1535, 390, 85, 18));
            State.Coins.Add(new Coin(1575, 355));
            State.Enemies.Add(new Enemy(1770, 380, 1745, 1825));
            State.Enemies.Add(new Enemy(2100, 490, 2050, 2170, EnemyKind.Armored));
        }
    }
}
