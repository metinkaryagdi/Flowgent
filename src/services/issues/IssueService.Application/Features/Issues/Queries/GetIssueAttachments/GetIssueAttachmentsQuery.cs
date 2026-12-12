using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueAttachments;

public sealed record GetIssueAttachmentsQuery(Guid IssueId) : IRequest<IReadOnlyList<IssueAttachmentDto>>;
