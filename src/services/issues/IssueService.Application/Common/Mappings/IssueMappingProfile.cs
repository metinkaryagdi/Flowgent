using AutoMapper;
using Flowgent.IssueService.Application.DTOs;
using Flowgent.IssueService.Application.ReadModels;
using Flowgent.IssueService.Domain.Entities;

namespace Flowgent.IssueService.Application.Common.Mappings;

public sealed class IssueMappingProfile : Profile
{
    public IssueMappingProfile()
    {
        CreateMap<Issue, IssueDto>();
        CreateMap<IssueAudit, IssueAuditDto>();
        CreateMap<IssueBoardItem, IssueBoardItemDto>();
        CreateMap<IssueAttachment, IssueAttachmentDto>();
        CreateMap<IssueComment, IssueCommentDto>();
    }
}
