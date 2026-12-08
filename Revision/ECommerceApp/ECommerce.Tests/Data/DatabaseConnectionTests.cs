using ECommerce.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Data
{
    public class DatabaseConnectionTests
    {
        [Fact]
        public async Task CanConnectToDatabase()
        {
            // Arrange
            using var connection =
                new SqliteConnection("Data Source=:memory:");

            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            await using var context =
                new ApplicationDbContext(options);

            // Act
            var canConnect =
                await context.Database.CanConnectAsync();

            // Assert
            Assert.True(canConnect);
        }
    }
}