namespace Game;

public static class GameFactory
{
    public static GameSession Create(string playerName)
    {
        var entrance = new Room("Вход", "Старая тропа ведёт к пещере и в лес.", null, "зелье");
        var cave = new Room("Пещера", "Здесь прячется страж ключа.", new Character("Страж", 45, 10), "ключ");
        var forest = new Room("Лес", "За воротами тебя ждёт главный враг.", new Character("Тёмный рыцарь", 60, 12));
        entrance.Connect("пещера", cave);
        entrance.Connect("лес", forest);
        cave.Connect("вход", entrance);
        forest.Connect("вход", entrance);
        return new GameSession(new Character(playerName, 100, 20), entrance, forest);
    }
}
