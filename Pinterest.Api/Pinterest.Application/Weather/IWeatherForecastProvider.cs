using Pinterest.Domain.Entities;

namespace Pinterest.Application.Weather
{
    /// <summary>Port implemented in Infrastructure.</summary>
    public interface IWeatherForecastProvider
    {
        Task<IReadOnlyList<WeatherForecast>> GetForecastAsync(int days, CancellationToken cancellationToken);
    }
}
