using UxComexStore.Models;

namespace UxComexStore.Interfaces
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        public void UpdateStatus(int id, OrderStatus status);
    }
}
