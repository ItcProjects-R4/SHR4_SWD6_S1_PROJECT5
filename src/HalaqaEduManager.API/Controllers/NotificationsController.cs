using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Notifications.Commands;
using HalaqaEduManager.Application.Features.Notifications.Queries;
using HalaqaEduManager.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public NotificationsController(ISender mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Send a notification to a user.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<NotificationDto>> Send([FromBody] SendNotificationCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    /// <summary>
    /// Send the same notification to multiple users.
    /// </summary>
    [HttpPost("bulk")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<NotificationDto>>> SendBulk([FromBody] SendNotificationsCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    /// <summary>
    /// Get all notifications for a user.
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<NotificationDto>>> GetUserNotifications(Guid userId)
    {
        if (!_currentUserService.HasRole("Admin") && _currentUserService.UserId != userId)
        {
            return Forbid();
        }
        var response = await _mediator.Send(new GetUserNotificationsQuery(userId));
        return Ok(response);
    }

    /// <summary>
    /// Get all notifications for the current authenticated user.
    /// </summary>
    [HttpGet("me")]
    public async Task<ActionResult<List<NotificationDto>>> GetMyNotifications()
    {
        if (!_currentUserService.UserId.HasValue)
            return Unauthorized();

        var response = await _mediator.Send(new GetUserNotificationsQuery(_currentUserService.UserId.Value));
        return Ok(response);
    }

    /// <summary>
    /// Get all notifications for admin users.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<NotificationDto>>> GetAllNotifications()
    {
        var response = await _mediator.Send(new GetAllNotificationsQuery());
        return Ok(response);
    }

    /// <summary>
    /// Get unread notification count for a user.
    /// </summary>
    [HttpGet("user/{userId}/unread-count")]
    public async Task<ActionResult<UnreadNotificationCountDto>> GetUnreadCount(Guid userId)
    {
        if (!_currentUserService.HasRole("Admin") && _currentUserService.UserId != userId)
        {
            return Forbid();
        }
        var response = await _mediator.Send(new GetUnreadNotificationCountQuery(userId));
        return Ok(response);
    }

    /// <summary>
    /// Get unread notification count for the current authenticated user.
    /// </summary>
    [HttpGet("me/unread-count")]
    public async Task<ActionResult<UnreadNotificationCountDto>> GetMyUnreadCount()
    {
        if (!_currentUserService.UserId.HasValue)
            return Unauthorized();

        var response = await _mediator.Send(new GetUnreadNotificationCountQuery(_currentUserService.UserId.Value));
        return Ok(response);
    }

    /// <summary>
    /// Mark a notification as read.
    /// </summary>
    [HttpPatch("{id}/read")]
    public async Task<ActionResult<bool>> MarkAsRead(Guid id)
    {
        var response = await _mediator.Send(new MarkNotificationAsReadCommand(id));
        return Ok(response);
    }

    /// <summary>
    /// Mark all notifications as read for a user.
    /// </summary>
    [HttpPatch("user/{userId}/read-all")]
    public async Task<ActionResult<bool>> MarkAllAsRead(Guid userId)
    {
        var response = await _mediator.Send(new MarkAllNotificationsAsReadCommand(userId));
        return Ok(response);
    }

    /// <summary>
    /// Mark all notifications as read for all users (admin only).
    /// </summary>
    [HttpPatch("read-all")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> MarkAllAsReadAll()
    {
        var response = await _mediator.Send(new MarkAllNotificationsAsReadForAllCommand());
        return Ok(response);
    }

    /// <summary>
    /// Delete a notification.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        var response = await _mediator.Send(new DeleteNotificationCommand(id));
        return Ok(response);
    }
}
