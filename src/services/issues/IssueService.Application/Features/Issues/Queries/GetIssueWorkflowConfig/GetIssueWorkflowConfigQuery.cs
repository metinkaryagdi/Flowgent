using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueWorkflowConfig;

public sealed record GetIssueWorkflowConfigQuery : IRequest<WorkflowConfigDto>;
