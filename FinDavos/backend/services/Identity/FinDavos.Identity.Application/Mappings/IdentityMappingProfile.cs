using AutoMapper;
using FinDavos.Identity.Contracts;
using FinDavos.Identity.Domain.Models;

namespace FinDavos.Identity.Application.Mappings;

public class IdentityMappingProfile : Profile
{
    public IdentityMappingProfile()
    {
        CreateMap<User, UserProfileDto>()
            .ForCtorParam(nameof(UserProfileDto.Roles), opt => opt.MapFrom(
                src => src.UserRoles.Select(ur => ur.Role.Name).ToList()));
    }
}
