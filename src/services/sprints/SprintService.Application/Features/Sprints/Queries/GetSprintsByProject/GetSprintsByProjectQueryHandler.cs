using AutoMapper;
using Flowgent.SprintService.Application.Abstractions;
using Flowgent.SprintService.Application.DTOs;
using MediatR;

namespace Flowgent.SprintService.Application.Features.Sprints.Queries.GetSprintsByProject;

public sealed class GetSprintsByProjectQueryHandler : IRequestHandler<GetSprintsByProjectQuery, IReadOnlyList<SprintDto>>
{
    private readonly ISprintRepository _repository;
    private readonly IMapper _mapper;

    public GetSprintsByProjectQueryHandler(ISprintRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<SprintDto>> Handle(GetSprintsByProjectQuery request, CancellationToken cancellationToken)
    {
        var sprints = await _repository.GetByProjectIdAsync(request.ProjectId, request.CallerOrgId, cancellationToken);
        return _mapper.Map<IReadOnlyList<SprintDto>>(sprints);
    }
}
