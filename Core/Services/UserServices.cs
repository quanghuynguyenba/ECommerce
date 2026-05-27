using AutoMapper;
using Core.DTO;
using Core.Entities;
using Core.Mappers;
using Core.RepositoryContracts;
using Core.ServiceContracts;

namespace Core.Services;

public class UserServices : IUserServices
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserServices(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? user =
            await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);
        if (user is null)
        {
            return null;
        }

        // return new AuthenticationResponse(user.UserId, user.Email, user.PersonName, user.Gender, "token", true);
        return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "token" };
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        ApplicationUser user = _mapper.Map<RegisterRequest, ApplicationUser>(registerRequest);

        ApplicationUser? registeredUser = await _userRepository.AddUser(user);

        if (registeredUser is null)
        {
            return null;
        }
        
        return _mapper.Map<AuthenticationResponse>(registeredUser) with { Success = true, Token = "token" };
    }
}