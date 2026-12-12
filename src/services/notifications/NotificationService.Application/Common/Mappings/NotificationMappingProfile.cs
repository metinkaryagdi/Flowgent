using AutoMapper;
using Flowgent.NotificationService.Application.DTOs;
using Flowgent.NotificationService.Domain.Entities;

namespace Flowgent.NotificationService.Application.Common.Mappings;

public sealed class NotificationMappingProfile : Profile
{
    public NotificationMappingProfile()
    {
        CreateMap<Notification, NotificationDto>();
    }
}
