using AutoMapper;
using Core.DTO;
using Core.Entities;

namespace Core.Mappers;

public class RegisterUserMappingProfile : Profile
{
    public RegisterUserMappingProfile()
    {
        CreateMap<RegisterRequest, ApplicationUser>();
    }
}