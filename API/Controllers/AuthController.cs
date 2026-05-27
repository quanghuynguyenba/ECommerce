using Core.DTO;
using Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserServices _userServices;

    public AuthController(IUserServices userServices)
    {
        _userServices = userServices;
    }

    //Endpoint for user registration use case
    [HttpPost("register")]
    public async Task<IActionResult?> Register(RegisterRequest registerRequest)
    {
        //Check for invalid register request
        if (registerRequest is null)
        {
            return BadRequest("Invalid registration data");
        }

        //Call the userService to handle registration
        AuthenticationResponse? response = await _userServices.Register(registerRequest);
        if (response is null || response.Success is false)
        {
            return BadRequest(response);
        }

        return Ok(response);
    }

    //Endpoint for user registration use case
    [HttpPost("login")]
    public async Task<IActionResult?> Login(LoginRequest loginRequest)
    {
        //Check for invalid login request
        if (loginRequest is null)
        {
            return BadRequest("Invalid login data");
        }

        //Call the userService to handle login
        AuthenticationResponse? response = await _userServices.Login(loginRequest);
        if (response == null || response?.Success is false)
        {
            return Unauthorized(response);
        }

        return Ok(response);
    }
}