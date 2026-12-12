using AutoMapper;
using Flowgent.IdentityService.Application.DTOs;
using Flowgent.IdentityService.Domain.Entities;

namespace Flowgent.IdentityService.Application.Common.Mappings;

public sealed class IdentityMappingProfile : Profile
{
    public IdentityMappingProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<Role, RoleDto>();

        CreateMap<Organization, OrganizationDto>()
            .ForMember(d => d.MemberCount, o => o.MapFrom(s => s.Members.Count));

        CreateMap<InviteToken, InviteDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));
    }
}