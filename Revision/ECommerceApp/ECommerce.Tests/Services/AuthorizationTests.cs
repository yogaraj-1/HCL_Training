
using ECommerce.Tests.Factories;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ECommerce.Tests.Services;

public class AuthorizationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthorizationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetCustomerTokenAsync()
    {
        string email = $"customer{Guid.NewGuid()}@test.com";

        var registerResponse = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                name = "Test Customer",
                email,
                password = "Customer@123"
            });

        registerResponse.EnsureSuccessStatusCode();

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email,
                password = "Customer@123"
            });

        loginResponse.EnsureSuccessStatusCode();

        var result = await loginResponse.Content
            .ReadFromJsonAsync<TokenResponse>();

        return result!.Token;
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "admin@test.com",
                password = "Admin@Test123"
            });

        loginResponse.EnsureSuccessStatusCode();

        var result = await loginResponse.Content
            .ReadFromJsonAsync<TokenResponse>();

        return result!.Token;
    }

    private async Task<HttpResponseMessage> GetWithTokenAsync(
        string url,
        string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return await _client.SendAsync(request);
    }

    // Products: Admin-only endpoint

    [Fact]
    public async Task Products_ShouldReturn401_WhenTokenIsMissing()
    {
        var response = await _client.GetAsync("/api/products");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Products_ShouldReturn403_WhenUserIsCustomer()
    {
        var token = await GetCustomerTokenAsync();

        var response = await GetWithTokenAsync(
            "/api/products",
            token);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task Products_ShouldReturn200_WhenUserIsAdmin()
    {
        var token = await GetAdminTokenAsync();

        var response = await GetWithTokenAsync(
            "/api/products",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    // Categories: Public listing endpoint

    [Fact]
    public async Task Categories_ShouldReturn200_WhenTokenIsMissing()
    {
        var response = await _client.GetAsync("/api/categories");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task Categories_ShouldReturn200_WhenUserIsCustomer()
    {
        var token = await GetCustomerTokenAsync();

        var response = await GetWithTokenAsync(
            "/api/categories",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task Categories_ShouldReturn200_WhenUserIsAdmin()
    {
        var token = await GetAdminTokenAsync();

        var response = await GetWithTokenAsync(
            "/api/categories",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    private class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}
