using ECommerce.UseCases.Common;
using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOs.Identity;

namespace ECommerce.UseCases.Services;

internal class AuthenticationService(IIdentityService identityService,ITokenService tokenService) : IAuthenticationService
{
    private readonly IIdentityService identityService = identityService;
    private readonly ITokenService tokenService = tokenService;

    public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
       => await identityService.CheckEmailExistsAsync(email, ct);

    public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
    {
        var userResult = await identityService.FindUserByEmailAsync(email, ct);

        var user = userResult.Data;

        var rolesRuslt = await identityService.GetUserRolesAsync(email, ct);

        var roles = rolesRuslt.Data;

        var token = tokenService.GenerateToken(user.Id, user.Email, user.Email, roles);
        return new UserDto(){
            DisplayName = user.DisplayName,
            Email = user.Email,
            Token = token,
            
        };
    }

    public async Task<Result<AdderssDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
    {
        return await identityService.GetUserAddressByEmailAsync(email, ct);
        
    }

    public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
    {
        // get user by email
       var userResult = await identityService.FindUserByEmailAsync(loginDto.Email);

        if (!userResult.IsSuccess)
            return Result<UserDto>.Fail(userResult.Errors);

        //check password

        var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password, ct);

        if(!passwordResult.IsSuccess)
            return Result<UserDto>.Fail(passwordResult.Errors);



            
        if(!passwordResult.Data)
            return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email or Password"));


        var user = userResult.Data;
        var rolesResult = await identityService.GetUserRolesAsync(loginDto.Email, ct);
        var roles = rolesResult.Data;

        var token =  tokenService.GenerateToken(user.Id, user.Email, user.UserName, roles);

        return new UserDto
        {
            Email = loginDto.Email,
            DisplayName = userResult.Data.DisplayName,
            Token = token
        };

    }

    public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
    {
       var userResult = await identityService.CreateUserAsync(registerDto, ct);

        if (!userResult.IsSuccess)
        {
            return Result<UserDto>.Fail(userResult.Errors);
        }

        var user = userResult.Data;
        var rolesResult = await identityService.GetUserRolesAsync(registerDto.Email, ct);
        var roles = rolesResult.Data;

        var token = tokenService.GenerateToken(user.Id, user.Email, user.UserName, roles);

        return Result<UserDto>.Ok(new UserDto()
        {
            Email = user.Email,
            DisplayName = user.DisplayName,
            Token = token
        });
    }

    public async Task<Result<AdderssDto>> UpSertUserAddressAsync(string email, AdderssDto addressDto, CancellationToken ct = default)
    {
        return await identityService.UpdateOrInsertUserAddressAsync(email, addressDto, ct);
    }
}
