using ECommerce.Api.Data;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Data
{
    public class DbContextConfigurationTests
    {
        [Fact]
        public void CategoryEntityIsConfigured()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite("Data Source=:memory:")
                .Options;

            using var context = new ApplicationDbContext(options);

            // Act
            var entity = context.Model.FindEntityType(typeof(Category));

            // Assert
            Assert.NotNull(entity);
            Assert.NotNull(entity!.FindPrimaryKey());
        }
    }
}