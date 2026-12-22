using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOs.Identity;
using Microsoft.AspNetCore.Mvc;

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
}
