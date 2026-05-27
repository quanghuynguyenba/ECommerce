using Core.DTO;

namespace Core.ServiceContracts;
/// <summary>
/// Contract for user service that contains use cases for users
/// </summary>
public interface IUserServices
{
    /// <summary>
    /// Method to handle user login use case and returns an AuthenticationResponse object that contains status of login
    /// </summary>
    /// <param name="loginRequest"></param>
    /// <returns></returns>
    Task<AuthenticationResponse?> Login(LoginRequest loginRequest);
    /// <summary>
    /// Method to handle user registration use case and returns and object of AuthenticationResponse type that represents status of registration
    /// </summary>
    /// <param name="registerRequest"></param>
    /// <returns></returns>
    Task<AuthenticationResponse?> Register(RegisterRequest registerRequest);
}