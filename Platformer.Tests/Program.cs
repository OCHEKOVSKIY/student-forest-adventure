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
var armored = new Enemy(100, 490, 80, 200, EnemyKind.Armored);
armored.Stomp();
Check(armored.Alive, "Бронированный враг выдерживает первый прыжок");
armored.Stomp();
Check(!armored.Alive, "Бронированный враг побеждается вторым прыжком");
var flyer = new Enemy(100, 390, 80, 200, EnemyKind.Flying);
double startY = flyer.Y;
for (var i = 0; i < 20; i++) flyer.Advance();
Check(flyer.Y != startY && flyer.X > 100, "Летающий враг движется по высоте и горизонтали");
Console.WriteLine("Проверки платформера пройдены");
