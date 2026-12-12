using Flowgent.StorageService.Application.DTOs;
using MediatR;

namespace Flowgent.StorageService.Application.Features.Files.Commands.FinalizeFile;

public sealed record FinalizeFileCommand(Guid FileId) : IRequest<StoredFileDto>;
