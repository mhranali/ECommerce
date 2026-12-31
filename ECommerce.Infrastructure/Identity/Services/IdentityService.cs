using ECommerce.Infrastructure.Identity.Entities;
using ECommerce.UseCases.Common;
using ECommerce.UseCases.Contracts;
using ECommerce.UseCases.DTOs.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace ECommerce.Infrastructure.Identity.Services;

public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    private readonly UserManager<ApplicationUser> userManager = userManager;

    public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
    {
        return await  userManager.FindByEmailAsync(email) is not null;

    }

    public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Result<bool>.Fail(Error.NotFound("user not found", $"user with email {email} is not found"));

        else
            return await userManager.CheckPasswordAsync(user, password);
    }

    public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
    {
        var user = new ApplicationUser
        {
            Email = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber,
            DisplayName = registerDto.DisplayName,
            UserName = registerDto.Username
        };

        var result = await userManager.CreateAsync(user, registerDto.Password);
        if(!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();

            return Result<IdentityUserResult>.Fail(errors);
        }

        return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.Email, user.DisplayName, user.UserName));
    }

    public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result<IdentityUserResult>.Fail(Error.NotFound("user not found", $"user with email {email} is not found"));

        else
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.Email, user.DisplayName, user.UserName));
    }

    public async Task<Result<AdderssDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
    {
        var user = await userManager.Users.Include(u => u.Address)
                                                        .FirstOrDefaultAsync(u => u.Email == email, ct);
        if (user?.Address is null)
            return Result<AdderssDto>.Fail(Error.NotFound("address not found", $"address for user with email {email} is not found"));

        var address = user.Address;
        return Result<AdderssDto>.Ok(new AdderssDto
        {
            FirstName = address.FirstName,
            LastName = address.LastName,
            Street = address.Street,
            City = address.City,
            Country = address.Country
        });
    }

    public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Error.NotFound("user not found", $"user with email {email} is not found");

        var roles = await userManager.GetRolesAsync(user);
        return roles.ToList();

    }

    public async Task<Result<AdderssDto>> UpdateOrInsertUserAddressAsync(string email, AdderssDto addressDto, CancellationToken ct = default)
    {
        var user = await userManager.Users.Include(u => u.Address)
                                   .FirstOrDefaultAsync(u => u.Email == email, ct);
        if (user?.Address is null)
        {
            user.Address = new Address()
            {
                FirstName = addressDto.FirstName,
                LastName = addressDto.LastName,
                Street = addressDto.Street,
                City = addressDto.City,
                Country = addressDto.Country
            };
        }
        else
        {
            user.Address.FirstName = addressDto.FirstName;
            user.Address.LastName = addressDto.LastName;
            user.Address.Street = addressDto.Street;
            user.Address.City = addressDto.City;
            user.Address.Country = addressDto.Country;
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
            return Result<AdderssDto>.Fail(errors);
        }
        return addressDto;
    }
}
