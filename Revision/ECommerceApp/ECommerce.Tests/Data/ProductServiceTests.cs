using ECommerce.Api.Services;

namespace ECommerce.Tests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public void GetProducts_ShouldReturnFourProducts()
        {
            // Arrange
            var service = new ProductService();

            // Act
            var products = service.GetProducts();

            // Assert
            Assert.NotNull(products);
            Assert.Equal(4, products.Count);
        }

        [Fact]
        public void GetProducts_ShouldContainLaptop()
        {
            // Arrange
            var service = new ProductService();

            // Act
            var products = service.GetProducts();

            // Assert
            Assert.Contains("Laptop", products);
        }
    }
}