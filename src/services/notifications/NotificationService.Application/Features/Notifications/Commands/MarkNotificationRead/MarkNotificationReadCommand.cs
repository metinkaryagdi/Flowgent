using Flowgent.NotificationService.Application.DTOs;
using MediatR;

namespace Flowgent.NotificationService.Application.Features.Notifications.Commands.MarkNotificationRead;

public sealed record MarkNotificationReadCommand(Guid NotificationId, Guid UserId) : IRequest<NotificationDto>;
