using Game;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

var game = GameFactory.Create("Тест");
Check(game.CurrentRoom.Name == "Вход", "Начальная комната");
Check(!game.Move("лес"), "Нельзя пройти без ключа");
Check(game.Take("зелье"), "Предмет можно подобрать");
Check(!game.Take("зелье"), "Предмет нельзя подобрать дважды");
Check(game.Move("пещера"), "Переход в пещеру");
Check(!game.Move("вход"), "Враг преграждает путь");
Check(!game.Take("ключ"), "Нельзя взять ключ во время боя");
while (game.HasEnemy && game.Player.IsAlive) game.Attack();
Check(game.Player.IsAlive, "Игрок может победить врага");
Check(game.Take("ключ"), "Ключ появляется после боя");
Check(game.Move("вход") && game.Move("лес"), "Ключ открывает проход");
while (game.HasEnemy && game.Player.IsAlive) game.Attack();
Check(game.Won, "После победы над последним врагом игра заканчивается");
Check(!game.Move("вход"), "После победы нельзя продолжать игру");
var secondGame = GameFactory.Create("Второй");
Check(!secondGame.Won && secondGame.Player.Health == 100, "Новая игра независима от первой");
Console.WriteLine("Все проверки пройдены");
