using AutoMapper;
using Flowgent.IssueService.Application.Abstractions;
using Flowgent.IssueService.Application.Common.Mappings;
using Flowgent.IssueService.Application.DTOs;
using MediatR;

namespace Flowgent.IssueService.Application.Features.Issues.Queries.GetIssueById;

public sealed class GetIssueByIdQueryHandler : IRequestHandler<GetIssueByIdQuery, IssueDto?>
{
    private readonly IIssueRepository _repository;
    private readonly IIssueBoardRepository _boardRepository;
    private readonly IMapper _mapper;

    public GetIssueByIdQueryHandler(IIssueRepository repository, IIssueBoardRepository boardRepository, IMapper mapper)
    {
        _repository = repository;
        _boardRepository = boardRepository;
        _mapper = mapper;
    }

    public async Task<IssueDto?> Handle(GetIssueByIdQuery request, CancellationToken cancellationToken)
    {
        var issue = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (issue is null)
            return null;

        var boardItem = await _boardRepository.GetByIssueIdAsync(issue.Id, cancellationToken);
        return IssueDtoFactory.Create(issue, boardItem?.SprintId);
    }
}
