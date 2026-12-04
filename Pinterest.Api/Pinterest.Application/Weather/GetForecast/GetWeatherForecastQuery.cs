using Pinterest.Application.Abstractions.Messaging;

namespace Pinterest.Application.Weather.GetForecast
{
    public sealed record GetWeatherForecastQuery(int Days = 5) : IQuery<IReadOnlyList<WeatherForecastResponse>>;
}
