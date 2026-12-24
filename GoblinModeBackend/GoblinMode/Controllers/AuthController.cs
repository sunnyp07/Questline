using GoblinMode.DTOs.Auth;
using GoblinMode.Extensions;
using GoblinMode.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GoblinMode.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<AspNetUser> userManager,
    SignInManager<AspNetUser> signInManager) : ControllerBase
{
    public readonly string[] DefaultErrors = ["Wrong username or password."];

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var aspNetUser = new AspNetUser { UserName = request.Username };

        var result = await userManager.CreateAsync(aspNetUser, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
        }

        await signInManager.SignInAsync(aspNetUser, isPersistent: true);

        return Ok(new { aspNetUser.Id, Username = aspNetUser.UserName });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await signInManager.PasswordSignInAsync(
            request.Username,
            request.Password,
            isPersistent: true,
            lockoutOnFailure: true);

        string[] errors = ["Wrong username or password."];

        return result.Succeeded
            ? Ok()
            : Unauthorized(new { errors });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() =>
        Ok(new { Id = User.GetAspNetUserId(), Username = User.Identity!.Name });
}