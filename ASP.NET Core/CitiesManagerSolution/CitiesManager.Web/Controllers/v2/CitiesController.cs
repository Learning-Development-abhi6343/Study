// <copyright file="CitiesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.Controllers.V2
{
    using Asp.Versioning;
    using CitiesManager.WebAPI.DatabaseContext;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides API operations for retrieving cities.
    /// </summary>
    [ApiVersion("2.0")]
    public class CitiesController : CustomControllerBase

    // public class CitiesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="CitiesController"/> class.
        /// </summary>
        /// <param name="db">The application database context.</param>
        public CitiesController(ApplicationDbContext db)
        {
            this._db = db;
        }

        /// <summary>
        /// To get list of cities (including city ID and city name) from 'cities' table.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains an action result with a collection of nullable city names sorted in ascending order.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<string?>>> GetCities()
        {
            return await this._db.Cities.OrderBy(temp => temp.CityName).Select(temp => temp.CityName).ToListAsync();
        }
    }
}