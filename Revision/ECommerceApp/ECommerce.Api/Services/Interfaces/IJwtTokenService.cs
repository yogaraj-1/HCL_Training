
using ECommerce.Api.Models;

namespace ECommerce.Api.Services.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
