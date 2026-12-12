// <copyright file="HomeController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ContactsManager.UI.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Provides administrative home-page functionality for authorized users.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        /// <summary>
        /// Displays the administration home page.
        /// </summary>
        /// <returns>The view result for the administration home page.</returns>
        // [Route("admin/home/index")]
        // [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
