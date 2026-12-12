using AutoMapper;
using Flowgent.StorageService.Application.DTOs;
using Flowgent.StorageService.Domain.Entities;

namespace Flowgent.StorageService.Application.Common.Mappings;

public sealed class StorageMappingProfile : Profile
{
    public StorageMappingProfile()
    {
        CreateMap<StoredFile, StoredFileDto>();
    }
}
