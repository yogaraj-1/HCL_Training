using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.Services;

public class AuthService(UserManager<ApplicationUser> userManager, IJwtTokenService jwt) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var email = request.Email.Trim();

        if (await userManager.FindByEmailAsync(email) is not null)
            throw new ConflictException("An account with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim()
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));

        // Public sign-up always creates a Customer; admins come from the AdminSeeder only.
        await userManager.AddToRoleAsync(user, Roles.Customer);

        return BuildResponse(user, Roles.Customer);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return BuildResponse(user, await GetRoleAsync(user));
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId)
                   ?? throw new UnauthorizedAccessException("User no longer exists.");

        return new CurrentUserDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = await GetRoleAsync(user)
        };
    }

    private async Task<string> GetRoleAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return roles.Contains(Roles.Admin) ? Roles.Admin : Roles.Customer;
    }

    private AuthResponseDto BuildResponse(ApplicationUser user, string role)
    {
        var (token, expiresAt) = jwt.CreateToken(user, role);
        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = role
        };
    }
}
