using ECommerce.UseCases.Common;
using ECommerce.UseCases.DTOs.Identity;

namespace ECommerce.UseCases.Contracts;

public interface IAuthenticationService
{
    Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);
   
    Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);

    Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default);

    Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default);

    Task<Result<AdderssDto>> GetUserAddressAsync(string email, CancellationToken ct = default);
    Task<Result<AdderssDto>> UpSertUserAddressAsync(string email, AdderssDto addressDto, CancellationToken ct = default);
}
