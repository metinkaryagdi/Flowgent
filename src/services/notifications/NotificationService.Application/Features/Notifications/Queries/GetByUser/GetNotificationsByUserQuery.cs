using Flowgent.NotificationService.Application.DTOs;
using MediatR;

namespace Flowgent.NotificationService.Application.Features.Notifications.Queries.GetByUser;

public sealed record GetNotificationsByUserQuery(Guid UserId) : IRequest<IReadOnlyList<NotificationDto>>;
