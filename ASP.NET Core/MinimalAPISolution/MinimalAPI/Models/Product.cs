// <copyright file="Product.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace MinimalAPI.Models
{
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Represents a product.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>A required integer between 0 and <see cref="int.MaxValue" />, inclusive.</value>
        [Required(ErrorMessage = "Id can't be blank")]
        [Range(0, int.MaxValue, ErrorMessage = "Id should be between 0 to maximum value of int")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the product name.
        /// </summary>
        /// <value>The product name, which is required for validation.</value>
        [Required(ErrorMessage = "Product Name can't be blank")]
        public string? ProductName { get; set; }

        /// <summary>
        /// Returns a string representation of the product.
        /// </summary>
        /// <returns>A formatted string containing the product ID and name.</returns>
        public override string ToString()
        {
            return $"Product ID: {this.Id}, Product Name: {this.ProductName}";
        }
    }
}
