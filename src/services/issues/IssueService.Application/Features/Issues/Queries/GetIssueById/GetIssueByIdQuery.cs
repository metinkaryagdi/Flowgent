using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueById;

public sealed record GetIssueByIdQuery(Guid Id) : IRequest<IssueDto?>;