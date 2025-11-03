using System.ComponentModel.DataAnnotations;

namespace UxComexStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int ClientId {  get; set; }

        [Required]
        public decimal TotalValue { get; set; }

        public DateTime OrderDate { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        public Client Client { get; set; }

        public List<OrderItem> Items { get; set; } = [];



        // Tests to validate are in UxComexStore.Tests/OrderTests.cs
        public void CalculateTotal() {
            TotalValue = Items.Sum(i => i.UnitPrice * i.Quantity);
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            if(newStatus == Status)
                throw new InvalidOperationException("The order is already in the specified status.");

            Status = newStatus;
        }
    }
}
