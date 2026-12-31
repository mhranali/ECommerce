using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

public class AuthenticationController(IAuthenticationService authenticationService) : ApiBaseController
{
    private readonly IAuthenticationService authenticationService = authenticationService;

    [HttpPost("Login")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct = default)
    {
        return ToActionResult(await authenticationService.LoginAsync(loginDto, ct));

    }

    [HttpPost("Register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct = default)
    {
        return ToActionResult(await authenticationService.RegisterAsync(registerDto, ct));
    }

    [HttpGet("EmailExists")]
    public async Task<ActionResult<bool>> CheckEmailExists([FromQuery] string email, CancellationToken ct = default)
    {
        return ToActionResult(await authenticationService.CheckEmailExistsAsync(email, ct));
    }

    [Authorize]
    [HttpGet("CurrentUser")]
    public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct = default)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new InvalidOperationException("Email claim not found");
        return ToActionResult(await authenticationService.GetCurrentUserAsync(email, ct));
    }

    [Authorize]
    [HttpGet("Address")]
    public async Task<ActionResult<AdderssDto>> GetUserAddress(CancellationToken ct = default)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new InvalidOperationException("Email claim not found");
        return ToActionResult(await authenticationService.GetUserAddressAsync(email, ct));
    }

    [Authorize]
    [HttpPut("Address")]
    public async Task<ActionResult<AdderssDto>> UpSertUserAddress(AdderssDto addressDto, CancellationToken ct = default)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new InvalidOperationException("Email claim not found");
        return ToActionResult(await authenticationService.UpSertUserAddressAsync(email, addressDto, ct));
    }
}
