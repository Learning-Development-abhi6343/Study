// <copyright file="City.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents a city.
    /// </summary>
    /// <remarks>A city has a unique identifier and a name.</remarks>
    public class City
    {
        /// <summary>Gets or sets the unique identifier of the city.</summary>
        /// <value>The city's unique identifier.</value>
        [Key]
        public Guid CityID { get; set; }

        /// <summary>Gets or sets the city name.</summary>
        /// <value>The city name, which must not be blank.</value>
        [Required(ErrorMessage = "City Name can't be blank")]
        public string? CityName { get; set; }
    }
}
