// <copyright file="CitiesController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.Controllers.V1
{
    using Asp.Versioning;
    using CitiesManager.WebAPI.DatabaseContext;
    using CitiesManager.WebAPI.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides API operations for retrieving, creating, updating, and deleting cities.
    /// </summary>
    // [Route("api/[controller]")]
    // [ApiController]
    [ApiVersion("1.0")]
    public class CitiesController : CustomControllerBase

    // public class CitiesController : ControllerBase
    {
        /// <summary>
        /// The application database context used for data access.
        /// </summary>
        private readonly ApplicationDbContext _db;

        /// <summary>Initializes a new instance of the <see cref="CitiesController" /> class.</summary>
        /// <param name="db">The application database context.</param>
        public CitiesController(ApplicationDbContext db)
        {
            this._db = db;
        }

        /// <summary>
        /// Retrieves all cities.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains all cities.</returns>
        // GET: api/City
        // [Produces("application/json")]
        // [Produces("application/xml")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<City>>> GetCities()
        {
            if (this._db.Cities is null)
            {
                return this.NotFound();
            }

            return await this._db.Cities.OrderBy(c => c.CityName).ToListAsync();
        }

        /// <summary>
        /// Retrieves a city by its unique identifier.
        /// </summary>
        /// <param name="cityid">The unique identifier of the city to retrieve.</param>
        /// <returns>The matching city when found; otherwise, a problem response with status code 400 for an invalid city ID.</returns>
        // GET: api/City/5
        [HttpGet("{cityid}")]
        public async Task<ActionResult<City>> GetCity(Guid cityid)
        {
            var city = await this._db.Cities.FindAsync(cityid);

            if (city is null)
            {
                return this.Problem(detail: "Invalid CityID", statusCode: 400, title: "City Search");

                // return this.NotFound();
            }

            return city;
        }

        /// <summary>
        /// Updates the name of an existing city.
        /// </summary>
        /// <param name="cityid">The identifier of the city to update.</param>
        /// <param name="city">The city data containing the identifier and updated name.</param>
        /// <returns>A bad request when the identifiers do not match, a not found response when the city does not exist, or a no
        /// content response after the update.</returns>
        // PUT: api/City/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{cityid}")]

        // public async Task<IActionResult> PutCity(Guid? cityid, City city)
        public async Task<IActionResult> PutCity(Guid? cityid, [Bind(nameof(City.CityID), nameof(City.CityName))] City city)
        {
            if (cityid != city.CityID)
            {
                return this.BadRequest();
            }

            // this._context.Entry(city).State = EntityState.Modified;
            var existingCity = await this._db.Cities.FindAsync(cityid.Value);
            if (existingCity is null)
            {
                return this.NotFound();
            }

            existingCity.CityName = city.CityName;
            try
            {
                await this._db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!this.CityExists(cityid))
                {
                    return this.NotFound();
                }
                else
                {
                    throw;
                }
            }

            return this.NoContent();
        }

        /// <summary>
        /// Creates a city and saves it to the database.
        /// </summary>
        /// <remarks>Only <see cref="City.CityID"/> and <see cref="City.CityName"/> are bound for this
        /// action.</remarks>
        /// <param name="city">The city to create.</param>
        /// <returns>A created response containing the city and its retrieval location.</returns>
        // POST: api/City
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<City>> PostCity([Bind(nameof(City.CityID), nameof(City.CityName))] City city)
        {
            this._db.Cities.Add(city);
            await this._db.SaveChangesAsync();

            return this.CreatedAtAction("GetCity", new { cityid = city.CityID }, city);
        }

        /// <summary>
        /// Deletes the city identified by the specified city ID.
        /// </summary>
        /// <param name="cityid">The unique ID of the city to delete.</param>
        /// <returns>A no-content response when deleted; otherwise, a not-found response.</returns>
        // DELETE: api/City/5
        [HttpDelete("{cityid}")]
        public async Task<IActionResult> DeleteCity(Guid? cityid)
        {
            var city = await this._db.Cities.FindAsync(cityid);
            if (city is null)
            {
                return this.NotFound();
            }

            this._db.Cities.Remove(city);
            await this._db.SaveChangesAsync();

            return this.NoContent();
        }

        /// <summary>
        /// Determines whether a city exists with the specified city identifier.
        /// </summary>
        /// <param name="cityid">The unique identifier of the city.</param>
        /// <returns><see langword="true"/> when a city with the specified identifier exists; otherwise, <see langword="false"/>.</returns>
        private bool CityExists(Guid? cityid)
        {
            return this._db.Cities.Any(e => e.CityID == cityid);
        }
    }
}