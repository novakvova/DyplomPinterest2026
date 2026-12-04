using Pinterest.Application.Weather;
using Pinterest.Domain.Entities;

namespace Pinterest.Infrastructure.Weather
{
    internal sealed class RandomWeatherForecastProvider : IWeatherForecastProvider
    {
        private static readonly string[] _summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        public Task<IReadOnlyList<WeatherForecast>> GetForecastAsync(int days, CancellationToken cancellationToken)
        {
            IReadOnlyList<WeatherForecast> forecasts = [.. Enumerable.Range(1, days).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = _summaries[Random.Shared.Next(_summaries.Length)]
            })];
            return Task.FromResult(forecasts);
        }
    }
}
