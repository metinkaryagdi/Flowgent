using Flowgent.StorageService.Application.DTOs;
using MediatR;

namespace Flowgent.StorageService.Application.Features.Files.Queries.GetFileById;

public sealed record GetFileByIdQuery(Guid FileId) : IRequest<StoredFileDto?>;
