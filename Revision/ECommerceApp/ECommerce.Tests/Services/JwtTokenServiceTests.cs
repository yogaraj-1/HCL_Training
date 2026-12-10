
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Tests.Services;

public class JwtTokenServiceTests
{
    private readonly JwtTokenService _jwtTokenService;

    public JwtTokenServiceTests()
    {
        var key = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(
                "MySuperSecretTestKey123456789012"
            )
        );

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = "ECommerce.Api",
            ["Jwt:Audience"] = "ECommerce.Client",
            ["Jwt:ExpiryMinutes"] = "60"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        _jwtTokenService = new JwtTokenService(configuration);
    }

    [Fact]
    public void GenerateToken_ShouldCreateValidTokenWithUserClaims()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@example.com",
            Role = "Customer",
            IsActive = true
        };

        // Act
        var tokenString = _jwtTokenService.GenerateToken(user);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(tokenString);

        // Assert
        Assert.True(handler.CanReadToken(tokenString));

        Assert.Equal("ECommerce.Api", token.Issuer);

        Assert.Contains(
            "ECommerce.Client",
            token.Audiences
        );

        Assert.Contains(
            token.Claims,
            c => c.Type == ClaimTypes.NameIdentifier &&
                 c.Value == "1"
        );

        Assert.Contains(
            token.Claims,
            c => c.Type == ClaimTypes.Email &&
                 c.Value == "customer@example.com"
        );

        Assert.Contains(
            token.Claims,
            c => c.Type == ClaimTypes.Role &&
                 c.Value == "Customer"
        );

        Assert.True(token.ValidTo > DateTime.UtcNow);
    }
    private TokenValidationParameters GetValidationParameters(
    string signingKey)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "ECommerce.Api",

            ValidateAudience = true,
            ValidAudience = "ECommerce.Client",

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(signingKey)
            ),

            ClockSkew = TimeSpan.Zero
        };
    }
    [Fact]
    public void ValidateToken_ShouldSucceed_WhenTokenIsValid()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "customer@example.com",
            Role = "Customer"
        };

        var tokenString = _jwtTokenService.GenerateToken(user);

        var key = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("MySuperSecretTestKey123456789012")
        );

        var handler = new JwtSecurityTokenHandler();

        // Act
        var principal = handler.ValidateToken(
            tokenString,
            GetValidationParameters(key),
            out _
        );

        // Assert
        Assert.Equal(
            "customer@example.com",
            principal.FindFirst(ClaimTypes.Email)?.Value
        );
    }
    [Fact]
    public void ValidateToken_ShouldFail_WhenSigningKeyIsInvalid()
    {
        // Arrange
        var user = new User
        {
            UserId = 1,
            Email = "customer@example.com",
            Role = "Customer"
        };

        var tokenString = _jwtTokenService.GenerateToken(user);

        var wrongKey = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("AnotherWrongTestKey123456789012")
        );

        var handler = new JwtSecurityTokenHandler();

        // Act & Assert
        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() =>
    handler.ValidateToken(
        tokenString,
        GetValidationParameters(wrongKey),
        out _
        )
    );
    }
    [Fact]
    public void ValidateToken_ShouldFail_WhenTokenIsExpired()
    {
        // Arrange
        var key = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("MySuperSecretTestKey123456789012")
        );

        var securityKey = new SymmetricSecurityKey(
            Convert.FromBase64String(key)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var expiredToken = new JwtSecurityToken(
            issuer: "ECommerce.Api",
            audience: "ECommerce.Client",
            claims: new[]
            {
            new Claim(ClaimTypes.Role, "Customer")
            },
            expires: DateTime.UtcNow.AddMinutes(-10),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(expiredToken);

        var handler = new JwtSecurityTokenHandler();

        // Act & Assert
        Assert.Throws<SecurityTokenExpiredException>(() =>
            handler.ValidateToken(
                tokenString,
                GetValidationParameters(key),
                out _
            )
        );
    }

}
