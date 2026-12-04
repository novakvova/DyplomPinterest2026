using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pinterest.Application.Weather.GetForecast;

namespace Pinterest.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<WeatherForecastResponse>>> Get(CancellationToken cancellationToken)
        {
            return Ok(await sender.Send(new GetWeatherForecastQuery(), cancellationToken));
        }
    }
}
