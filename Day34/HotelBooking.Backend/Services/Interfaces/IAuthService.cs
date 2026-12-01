using HotelBooking.DTOs;

namespace HotelBooking.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<CurrentUserDto> GetCurrentUserAsync(string userId);
}
