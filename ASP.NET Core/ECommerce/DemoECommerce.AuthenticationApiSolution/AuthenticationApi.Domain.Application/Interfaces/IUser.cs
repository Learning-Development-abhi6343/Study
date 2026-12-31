using AuthenticationApi.Application.DTOs;
using eCommerce.SharedLibrary.Responses;

namespace AuthenticationApi.Application.Interfaces
{
    /// <summary>
    /// Represents a user in the system.
    /// </summary>
    public interface IUser
    {
        /// <summary>
        /// Registers a new application user asynchronously.
        /// </summary>
        /// <param name="appUserDTO">The user information required for registration.</param>
        /// <returns>A task that represents the asynchronous operation and contains the registration response.</returns>
        Task<Response> Register(AppUserDTO appUserDTO);

        /// <summary>
        /// Authenticates a user using the provided login credentials.
        /// </summary>
        /// <param name="loginDTO">The user's login credentials.</param>
        /// <returns>A task that represents the asynchronous operation and contains the login response.</returns>
        Task<Response> Login(LoginDTO loginDTO);

        /// <summary>
        /// Asynchronously retrieves a user by their identifier.
        /// </summary>
        /// <param name="userId">The unique identifier of the user to retrieve.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the user's data transfer object.</returns>
        Task<GetUserDTO> GetUser(int userId);
    }
}
