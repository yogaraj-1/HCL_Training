
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Text;

namespace ECommerce.Tests.Factories;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"ECommerceTestDatabase_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            var testKey = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(
                    "TestSigningKey12345678901234567890"
                )
            );

            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Key"] = testKey,
                ["Jwt:Issuer"] = "ECommerce.Api",
                ["Jwt:Audience"] = "ECommerce.Client",
                ["Jwt:ExpiryMinutes"] = "60",

                ["Admin:Email"] = "admin@test.com",
                ["Admin:Password"] = "Admin@Test123"
            };

            config.AddInMemoryCollection(settings);
        });

        builder.ConfigureServices(services =>
        {
            // Remove the original SQL Server configuration.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();

            services.RemoveAll<
                IDbContextOptionsConfiguration<ApplicationDbContext>
            >();

            // Register InMemory database for integration tests.
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
            });
        });
    }
}
