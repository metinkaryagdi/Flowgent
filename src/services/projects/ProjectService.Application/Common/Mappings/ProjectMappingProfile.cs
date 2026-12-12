using AutoMapper;
using Flowgent.ProjectService.Application.DTOs;
using Flowgent.ProjectService.Domain.Entities;

namespace Flowgent.ProjectService.Application.Common.Mappings;

public sealed class ProjectMappingProfile : Profile
{
    public ProjectMappingProfile()
    {
        CreateMap<Project, ProjectDto>();
        CreateMap<ProjectMember, ProjectMemberDto>();
    }
}
