// <copyright file="CustomControllerBase.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace CitiesManager.WebAPI.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Provides shared ASP.NET Core MVC controller behavior for API controllers.
    /// </summary>
    /// <remarks>ApiController enables Web API conventions, and api/v{version:apiVersion}/[controller] defines
    /// versioned controller routes.</remarks>
    // [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/[controller]")]

    // [Route("api/[controller]")]
    [ApiController]
    public class CustomControllerBase : ControllerBase
    {
    }
}