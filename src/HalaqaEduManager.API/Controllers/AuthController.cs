using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Authentication.Commands.Login;
using HalaqaEduManager.Application.Features.Authentication.Commands.Register;
using HalaqaEduManager.Application.Features.Authentication.Commands.VerifyEmail;
using HalaqaEduManager.Application.Features.Authentication.Commands.ResendOtp;
using HalaqaEduManager.Application.Features.Authentication.Commands.ForgotPassword;
using HalaqaEduManager.Application.Features.Authentication.Commands.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly IWebHostEnvironment _env;

    public AuthController(ISender mediator, IWebHostEnvironment env)
    {
        _mediator = mediator;
        _env = env;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            
            // Set the token as an httpOnly cookie
            var isDevelopment = _env.IsDevelopment();
            Response.Cookies.Append("halaqa_auth_token", response.Token!, new CookieOptions
            {
                HttpOnly = true,
                Secure = !isDevelopment,           // false on HTTP (dev), true on HTTPS (prod)
                SameSite = isDevelopment            // Lax allows cross-origin in dev, Strict in prod
                    ? SameSiteMode.Lax
                    : SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            // Return user info without the token (it's in the cookie now)
            return Ok(new AuthResponse
            {
                UserId = response.UserId,
                FirstName = response.FirstName,
                LastName = response.LastName,
                Email = response.Email,
                Token = null, // Don't return token in response
                Roles = response.Roles
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("verify-email")]
    public async Task<ActionResult<AuthResponse>> VerifyEmail([FromBody] VerifyEmailCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            
            // Set the token as an httpOnly cookie
            var isDevelopment = _env.IsDevelopment();
            Response.Cookies.Append("halaqa_auth_token", response.Token!, new CookieOptions
            {
                HttpOnly = true,
                Secure = !isDevelopment,           // false on HTTP (dev), true on HTTPS (prod)
                SameSite = isDevelopment            // Lax allows cross-origin in dev, Strict in prod
                    ? SameSiteMode.Lax
                    : SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddHours(1)
            });

            // Return user info without the token (it's in the cookie now)
            return Ok(new AuthResponse
            {
                UserId = response.UserId,
                FirstName = response.FirstName,
                LastName = response.LastName,
                Email = response.Email,
                Token = null, // Don't return token in response
                Roles = response.Roles
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("resend-otp")]
    public async Task<ActionResult<bool>> ResendOtp([FromBody] ResendOtpCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("forgot-password")]
    public async Task<ActionResult<bool>> ForgotPassword([FromBody] ForgotPasswordCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<bool>> ResetPassword([FromBody] ResetPasswordCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("logout")]
    public ActionResult Logout()
    {
        // Clear the auth cookie
        Response.Cookies.Delete("halaqa_auth_token");
        return Ok(new { message = "Logged out successfully." });
    }
}
