// <copyright file="ApplicationDbContext.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.DatabaseContext
{
    using CitiesManager.WebAPI.Models;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides access to and configuration for the application's database entities.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
        /// </summary>
        /// <param name="options">The options for configuring the database context.</param>
        public ApplicationDbContext(DbContextOptions options)
            : base(options)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
        /// </summary>
        public ApplicationDbContext()
        {
        }

        /// <summary>
        /// Gets or sets the cities in the application database.
        /// </summary>
        public virtual DbSet<City> Cities { get; set; }

        /// <summary>
        /// Configures the entity model and seeds initial city data.
        /// </summary>
        /// <param name="modelBuilder">The builder used to configure the entity model.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<City>().HasData(new City() { CityID = Guid.Parse("CCEC09C0-2C05-4610-BF22-FBAAEB94D0EC"), CityName = "New York" });
            modelBuilder.Entity<City>().HasData(new City() { CityID = Guid.Parse("FE49360E-9D5C-4C0F-9B16-BDD1BD6242F5"), CityName = "London" });
        }
    }
}
