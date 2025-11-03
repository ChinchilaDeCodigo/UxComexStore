using UxComexStore.Models;
using Xunit;

namespace UxComexStore.Tests
{
    public class OrderTests
    {
        [Fact]
        public void CalculateTotal_ShouldSumAllItems()
        {
            // Arrange
            var order = new Order
            {
                Items = new List<OrderItem>
                {
                    new OrderItem { Quantity = 2, UnitPrice = 10.0m },
                    new OrderItem { Quantity = 1, UnitPrice = 20.0m },
                    new OrderItem { Quantity = 3, UnitPrice = 5.0m }
                }
            };

            // Act
            order.CalculateTotal();

            // Assert
            Assert.Equal(55.0m, order.TotalValue);
        }

        [Fact]
        public void ChangeStatus_ShouldUpdateStatus_WhenDifferent()
        {
            // Arrange
            var order = new Order();

            // Act
            order.ChangeStatus(OrderStatus.Processing);

            // Assert
            Assert.Equal(OrderStatus.Processing, order.Status);
        }

        [Fact]
        public void ChangeStatus_ShouldThrow_WhenSame()
        {
            // Arrange
            var order = new Order();

            // Act
            var exception = Assert.Throws<InvalidOperationException>(() => order.ChangeStatus(OrderStatus.New));

            // Assert
            Assert.Equal("The order is already in the specified status.", exception.Message);
        }
    }
}
