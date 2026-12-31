using AuthenticationApi.Application.DTOs;
using AuthenticationApi.Application.Interfaces;
using eCommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationApi.Presentation.Controllers
{
    /// <summary>
    /// Handles authentication requests.
    /// </summary>
    /// <param name="userInterface">The user service used for authentication.</param>
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthenticationController(IUser userInterface) : ControllerBase
    {
        /// <summary>
        /// Registers a new application user.
        /// </summary>
        /// <param name="appUserDTO">The user information required for registration.</param>
        /// <returns>A task that resolves to an HTTP 200 response with the registration result on success, or an HTTP 400 response if validation or registration fails.</returns>
        [HttpPost("register")]
        public async Task<ActionResult<Response>> Register(AppUserDTO appUserDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await userInterface.Register(appUserDTO);
            return result.Flag ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Authenticates a user using the provided login credentials.
        /// </summary>
        /// <param name="loginDTO">The user's login credentials.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains an HTTP 200 response if authentication succeeds, or an HTTP 400 response if validation or authentication fails.</returns>
        [HttpPost("login")]
        public async Task<ActionResult<Response>> Login(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await userInterface.Login(loginDTO);
            return result.Flag ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Retrieves a user by their identifier.
        /// </summary>
        /// <param name="id">The positive identifier of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains the user if found, a bad request response if the identifier is invalid, or a not found response if the user does not exist.</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<GetUserDTO>> GetUser(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user Id");
            var user = await userInterface.GetUser(id);
            return user.Id > 0 ? Ok(user) : NotFound();
        }
    }
}
