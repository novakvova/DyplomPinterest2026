using Pinterest.Application.Abstractions.Messaging;

namespace Pinterest.Application.Weather.GetForecast
{
    internal sealed class GetWeatherForecastQueryHandler(IWeatherForecastProvider provider)
        : IQueryHandler<GetWeatherForecastQuery, IReadOnlyList<WeatherForecastResponse>>
    {
        public async Task<IReadOnlyList<WeatherForecastResponse>> Handle(
            GetWeatherForecastQuery query, CancellationToken cancellationToken)
        {
            var forecasts = await provider.GetForecastAsync(query.Days, cancellationToken);
            return [.. forecasts.Select(WeatherForecastResponse.From)];
        }
    }
}
