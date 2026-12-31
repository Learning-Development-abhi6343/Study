// <copyright file="TestController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace CitiesManager.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Provides test endpoints for the ASP.NET Core application.
    /// </summary>
    /// <remarks>Inherits controller behavior from CustomControllerBase and exposes routes under the Test
    /// route.</remarks>
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : CustomControllerBase

    // public class TestController : ControllerBase
    {
        /*/// <summary>
        /// Returns a greeting message.
        /// </summary>
        /// <returns>The greeting message.</returns>
        [HttpGet]

        // Swashbuckle.AspNetCore.SwaggerGen.SwaggerGeneratorException: Conflicting method/path combination "GET api/Test" for actions - CitiesManager.WebAPI.Controllers.TestController.GetHello (CitiesManager.WebAPI), CitiesManager.WebAPI.Controllers.TestController.Method (CitiesManager.WebAPI). Actions require a unique method/path combination for Swagger/OpenAPI 2.0 and 3.0. Use ConflictingActionsResolver as a workaround or provide your own implementation of PathGroupSelector.
        public string Method()
        {
            return "Hello World from Method";
        }*/

        /// <summary>
        /// Returns a hello world message.
        /// </summary>
        /// <returns>The string "Hello World from GetHello".</returns>
        [HttpGet] // Mention Http method for swagger to work

        // Ambiguous HTTP method for action - CitiesManager.WebAPI.Controllers.TestController.GetHello (CitiesManager.WebAPI). Actions require an explicit HttpMethod binding for Swagger/OpenAPI 3.0
        public string GetHello()
        {
            return "Hello World from GetHello";
        }
    }
}
