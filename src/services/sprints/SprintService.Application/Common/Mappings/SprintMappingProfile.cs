using AutoMapper;
using Flowgent.SprintService.Application.DTOs;
using Flowgent.SprintService.Application.ReadModels;
using Flowgent.SprintService.Domain.Entities;

namespace Flowgent.SprintService.Application.Common.Mappings;

public sealed class SprintMappingProfile : Profile
{
    public SprintMappingProfile()
    {
        CreateMap<Sprint, SprintDto>();
        CreateMap<SprintIssue, SprintIssueDto>();
    }
}
