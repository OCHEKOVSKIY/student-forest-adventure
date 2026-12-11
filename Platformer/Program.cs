using System.Text.Json;
using Platformer;

var game = new PlatformGame();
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
