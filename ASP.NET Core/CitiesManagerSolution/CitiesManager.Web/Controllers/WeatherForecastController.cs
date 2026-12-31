// <copyright file="WeatherForecastController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Provides weather forecast data for API clients.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching",
        ];

        /// <summary>
        /// Retrieves a forecast for the next five days.
        /// </summary>
        /// <remarks>Forecast dates and temperature values are generated for demonstration
        /// purposes.</remarks>
        /// <returns>An enumerable collection of weather forecasts.</returns>
        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            return
            [
                .. Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)],
                }),
            ];
        }
    }
}
