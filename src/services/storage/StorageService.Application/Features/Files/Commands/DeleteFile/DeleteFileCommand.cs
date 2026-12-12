using MediatR;

namespace Flowgent.StorageService.Application.Features.Files.Commands.DeleteFile;

public sealed record DeleteFileCommand(Guid FileId) : IRequest;
