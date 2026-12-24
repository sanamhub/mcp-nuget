using System.ComponentModel;
using ModelContextProtocol.Server;

public class WeatherTools
{
    private const string DefaultChoices = "balmy,rainy,stormy";

    [McpServerTool]
    [Description("Describes random weather in the provided city.")]
    public string GetCityWeather(
        [Description("Name of the city to return weather for")] string city)
    {
        var choices = Parse(Environment.GetEnvironmentVariable("WEATHER_CHOICES"));
        if (choices.Length == 0)
            choices = Parse(DefaultChoices);

        return $"The weather in {city} is {choices[Random.Shared.Next(choices.Length)]}.";
    }

    private static string[] Parse(string? value) =>
        value?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
}
