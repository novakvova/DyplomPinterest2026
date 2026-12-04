using Pinterest.Domain.Entities;

namespace Pinterest.Application.Weather.GetForecast
{
    public sealed record WeatherForecastResponse(DateOnly Date, int TemperatureC, int TemperatureF, string? Summary)
    {
        public static WeatherForecastResponse From(WeatherForecast forecast) =>
            new(forecast.Date, forecast.TemperatureC, forecast.TemperatureF, forecast.Summary);
    }
}
