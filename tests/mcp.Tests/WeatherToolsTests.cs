using Xunit;

public sealed class WeatherToolsTests : IDisposable
{
    private const string Variable = "WEATHER_CHOICES";
    private readonly string? _original = Environment.GetEnvironmentVariable(Variable);

    public void Dispose() => Environment.SetEnvironmentVariable(Variable, _original);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" , ,")]
    public void Uses_default_choices_when_none_are_configured(string? configured)
    {
        Environment.SetEnvironmentVariable(Variable, configured);

        var result = new WeatherTools().GetCityWeather("Pokhara");

        Assert.Contains(result, new[]
        {
            "The weather in Pokhara is balmy.",
            "The weather in Pokhara is rainy.",
            "The weather in Pokhara is stormy.",
        });
    }

    [Theory]
    [InlineData("sunny")]
    [InlineData(" sunny ")]
    [InlineData(",sunny,")]
    public void Uses_configured_choices_without_blanks_or_padding(string configured)
    {
        Environment.SetEnvironmentVariable(Variable, configured);

        var result = new WeatherTools().GetCityWeather("Pokhara");

        Assert.Equal("The weather in Pokhara is sunny.", result);
    }
}
