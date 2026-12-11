using System.Text.Json;
using Platformer;

var startingLevel = args.Length > 0 && int.TryParse(args[0], out var number) && number is >= 1 and <= 10 ? number : 1;
var game = new PlatformGame(startingLevel);
string? line;
while ((line = Console.ReadLine()) != null)
{
    try
    {
        var input = JsonSerializer.Deserialize<Input>(line, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new Input();
        game.Step(input);
        Console.WriteLine(JsonSerializer.Serialize(game.State, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
    catch (JsonException)
    {
        Console.WriteLine("{}");
    }
}
