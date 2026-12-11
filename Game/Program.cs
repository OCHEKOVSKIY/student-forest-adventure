using Game;

Console.WriteLine("Путь через лес");
Console.Write("Имя героя: ");
var name = Console.ReadLine();
var game = GameFactory.Create(string.IsNullOrWhiteSpace(name) ? "Герой" : name);

Console.WriteLine("Найди ключ в пещере и победи рыцаря в лесу.");
Console.WriteLine("Команды: осмотр, идти название, взять название, удар, зелье, сумка, выход");

while (!game.IsOver)
{
    Console.WriteLine();
    Console.Write($"{game.CurrentRoom.Name} | здоровье {game.Player.Health}/{game.Player.MaxHealth} > ");
    var line = Console.ReadLine();
    if (line == null) break;
    var parts = line.Trim().ToLowerInvariant().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 0) continue;
    var argument = parts.Length > 1 ? parts[1].Trim() : "";

    switch (parts[0])
    {
        case "осмотр":
            Console.WriteLine(game.CurrentRoom.Description);
            Console.WriteLine("Пути: " + string.Join(", ", game.CurrentRoom.Exits));
            Console.WriteLine("Предметы: " + (game.CurrentRoom.Items.Count == 0 ? "нет" : string.Join(", ", game.CurrentRoom.Items)));
            if (game.HasEnemy) Console.WriteLine($"Враг: {game.CurrentRoom.Enemy!.Name}, здоровье {game.CurrentRoom.Enemy.Health}");
            break;
        case "идти":
            Console.WriteLine(game.Move(argument) ? "Ты перешёл в другую комнату." : "Не получилось пройти. Проверь путь, врага и ключ.");
            break;
        case "взять":
            Console.WriteLine(game.Take(argument) ? "Предмет в сумке." : "Не получилось взять предмет.");
            break;
        case "удар":
            if (game.Attack()) Console.WriteLine(game.HasEnemy ? $"Здоровье врага: {game.CurrentRoom.Enemy!.Health}" : "Враг побеждён!");
            else Console.WriteLine("Здесь не с кем сражаться.");
            break;
        case "зелье":
            Console.WriteLine(game.UsePotion() ? "Ты выпил зелье." : "Зелье сейчас использовать нельзя.");
            break;
        case "сумка":
            Console.WriteLine(game.Inventory.Items.Count == 0 ? "Сумка пуста." : string.Join(", ", game.Inventory.Items));
            break;
        case "выход":
            return;
        default:
            Console.WriteLine("Неизвестная команда.");
            break;
    }
}

if (game.Won) Console.WriteLine("Рыцарь побеждён. Ты победил!");
else if (!game.Player.IsAlive) Console.WriteLine("Герой проиграл. Попробуй ещё раз.");
