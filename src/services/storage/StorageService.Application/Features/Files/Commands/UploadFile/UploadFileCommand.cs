using Flowgent.StorageService.Application.DTOs;
using MediatR;

namespace Flowgent.StorageService.Application.Features.Files.Commands.UploadFile;

public sealed record UploadFileCommand(
    string FileName,
    string ContentType,
    long SizeBytes,
    string StoragePath,
    Guid UploadedByUserId) : IRequest<StoredFileDto>;
