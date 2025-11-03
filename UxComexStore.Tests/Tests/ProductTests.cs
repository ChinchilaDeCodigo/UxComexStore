using UxComexStore.Models;
using Xunit;

namespace UxComexStore.Tests
{
    public class ProductTests
    {

        [Fact]
        public void ShouldReturnTrue_WhenProductIsValid()
        {
            // Arrange
            var product = new Product
            {
                Name = "Valid Product",
                Price = 99.99m,
                Stock = 10
            };

            // Act
            var isValid = product.IsValid();

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void ShouldReturnFalse_WhenProductIsInvalid()
        {
            // Arrange
            var product = new Product
            {
                Name = "", // Invalid name
                Price = 0.0m, // Invalid price
                Stock = 0 // Invalid stock
            };

            // Act
            var isValid = product.IsValid();

            // Assert
            Assert.False(isValid);
        }

        [Fact]
        public void ShouldReturnFalse_WhenProductHasInvalidPrice()
        {
            // Arrange
            var product = new Product
            {
                Name = "Product with Invalid Price",
                Price = 10000.00m, // Invalid price
                Stock = 10
            };

            // Act
            var isValid = product.IsValid();

            // Assert
            Assert.False(isValid);
        }
    }
}
