using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Notifications.Commands;

// ───── Send Notification ─────
public record SendNotificationCommand(
    Guid UserId,
    string Title,
    string Message,
    NotificationType Type) : IRequest<NotificationDto>;

public record SendNotificationsCommand(
    IEnumerable<Guid> UserIds,
    string Title,
    string Message,
    NotificationType Type) : IRequest<List<NotificationDto>>;

public class SendNotificationCommandHandler : IRequestHandler<SendNotificationCommand, NotificationDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public SendNotificationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<NotificationDto> Handle(SendNotificationCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        var notification = new Notification
        {
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Type = request.Type,
            IsRead = false
        };

        await _unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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

public class SendNotificationsCommandHandler : IRequestHandler<SendNotificationsCommand, List<NotificationDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SendNotificationsCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<NotificationDto>> Handle(SendNotificationsCommand request, CancellationToken cancellationToken)
    {
        var userIds = request.UserIds.Distinct().ToList();
        if (!userIds.Any())
        {
            return new List<NotificationDto>();
        }

        var users = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => userIds.Contains(u.Id),
            cancellationToken: cancellationToken);

        var notifications = new List<NotificationDto>();

        foreach (var user in users)
        {
            var notification = new Notification
            {
                UserId = user.Id,
                Title = request.Title,
                Message = request.Message,
                Type = request.Type,
                IsRead = false
            };

            await _unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
            notifications.Add(new NotificationDto
            {
                Id = notification.Id,
                UserId = notification.UserId,
                Title = notification.Title,
                Message = notification.Message,
                Type = notification.Type,
                IsRead = notification.IsRead,
                ReadAt = notification.ReadAt,
                CreatedAt = notification.CreatedAt
            });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return notifications;
    }
}

// ───── Mark Notification as Read ─────
public record MarkNotificationAsReadCommand(Guid Id) : IRequest<bool>;

public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkNotificationAsReadCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _unitOfWork.Repository<Notification>().GetByIdAsync(request.Id, cancellationToken);
        if (notification == null)
            throw new NotFoundException(nameof(Notification), request.Id);

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;
        notification.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Repository<Notification>().Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}

// ───── Mark All Notifications as Read ─────
public record MarkAllNotificationsAsReadCommand(Guid UserId) : IRequest<bool>;

public class MarkAllNotificationsAsReadCommandHandler : IRequestHandler<MarkAllNotificationsAsReadCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkAllNotificationsAsReadCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.Repository<Notification>().GetAsync(
            predicate: n => n.UserId == request.UserId && !n.IsRead,
            cancellationToken: cancellationToken);

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Repository<Notification>().Update(notification);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

// ───── Mark All Notifications as Read for All Users (Admin) ─────
public record MarkAllNotificationsAsReadForAllCommand() : IRequest<bool>;

public class MarkAllNotificationsAsReadForAllCommandHandler : IRequestHandler<MarkAllNotificationsAsReadForAllCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public MarkAllNotificationsAsReadForAllCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(MarkAllNotificationsAsReadForAllCommand request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.Repository<Notification>().GetAsync(
            predicate: n => !n.IsRead,
            cancellationToken: cancellationToken);

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Repository<Notification>().Update(notification);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

// ───── Delete Notification ─────
public record DeleteNotificationCommand(Guid Id) : IRequest<bool>;

public class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteNotificationCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _unitOfWork.Repository<Notification>().GetByIdAsync(request.Id, cancellationToken);
        if (notification == null)
            throw new NotFoundException(nameof(Notification), request.Id);

        _unitOfWork.Repository<Notification>().Delete(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
