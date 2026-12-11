using Platformer;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

var game = new PlatformGame();
for (var i = 0; i < 90; i++) game.Step(new Input());
Check(game.State.Grounded, "Герой должен стоять на земле");
double x = game.State.X;
for (var i = 0; i < 20; i++) game.Step(new Input(Right: true));
Check(game.State.X > x, "Герой должен двигаться вправо");
double y = game.State.Y;
game.Step(new Input(Jump: true));
Check(game.State.Y < y, "Герой должен подпрыгнуть");
game.Step(new Input(Restart: true));
Check(game.State.X == 50 && game.State.Health == 3 && game.State.Level == 1, "Перезапуск должен начать игру заново");
var other = new PlatformGame();
for (var i = 0; i < 10; i++) game.Step(new Input(Right: true));
Check(other.State.X == 50, "Игры должны быть независимы");
Console.WriteLine("Проверки платформера пройдены");
