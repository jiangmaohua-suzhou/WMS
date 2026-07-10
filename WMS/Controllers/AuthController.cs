using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Common;
using WMS.Application.DTOs.Auth;
using WMS.Application.Interfaces;

namespace WMS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, IJwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResult<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        var user = await authService.GetCurrentUserAsync(result.Username)
            ?? throw new WMS.Application.Exceptions.NotFoundException("用户不存在");
        result.Token = jwtTokenService.GenerateToken(user.Id, user.Username, user.Role);
        return Ok(ApiResult<LoginResponse>.Ok(result));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResult<UserDto>>> Register([FromBody] RegisterRequest request)
    {
        var user = await authService.RegisterAsync(request);
        return Ok(ApiResult<UserDto>.Ok(user, "注册成功"));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResult<UserDto>>> Me()
    {
        var username = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(username))
            return Unauthorized(ApiResult<UserDto>.Fail("未授权", 401));

        var user = await authService.GetCurrentUserAsync(username);
        return user is null
            ? NotFound(ApiResult<UserDto>.Fail("用户不存在", 404))
            : Ok(ApiResult<UserDto>.Ok(user));
    }
}
