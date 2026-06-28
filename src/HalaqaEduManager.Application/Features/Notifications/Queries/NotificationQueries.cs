using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Notifications.Queries;

// ───── Get User Notifications ─────
public record GetUserNotificationsQuery(Guid UserId) : IRequest<List<NotificationDto>>;

// ───── Get All Notifications (Admin) ─────
public record GetAllNotificationsQuery() : IRequest<List<NotificationDto>>;

// ───── Get Unread Count ─────
public record GetUnreadNotificationCountQuery(Guid UserId) : IRequest<UnreadNotificationCountDto>;

public class NotificationQueryHandlers :
    IRequestHandler<GetUserNotificationsQuery, List<NotificationDto>>,
    IRequestHandler<GetAllNotificationsQuery, List<NotificationDto>>,
    IRequestHandler<GetUnreadNotificationCountQuery, UnreadNotificationCountDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.Repository<Notification>().GetAsync(
            predicate: n => n.UserId == request.UserId,
            orderBy: q => q.OrderByDescending(n => n.CreatedAt),
            cancellationToken: cancellationToken);

        return notifications.Select(MapToDto).ToList();
    }

    public async Task<List<NotificationDto>> Handle(GetAllNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.Repository<Notification>().GetAsync(
            orderBy: q => q.OrderByDescending(n => n.CreatedAt),
            cancellationToken: cancellationToken);

        return notifications.Select(MapToDto).ToList();
    }

    public async Task<UnreadNotificationCountDto> Handle(GetUnreadNotificationCountQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.Repository<Notification>().GetAsync(
            predicate: n => n.UserId == request.UserId && !n.IsRead,
            cancellationToken: cancellationToken);

        return new UnreadNotificationCountDto { Count = notifications.Count };
    }

    private static NotificationDto MapToDto(Notification notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            UserId = notification.UserId,
            Title = notification.Title,
            Message = notification.Message,
            Type = notification.Type,
            IsRead = notification.IsRead,
            ReadAt = notification.ReadAt,
            CreatedAt = notification.CreatedAt
        };
    }
}
