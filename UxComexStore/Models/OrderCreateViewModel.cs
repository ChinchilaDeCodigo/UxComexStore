namespace UxComexStore.Models
{
    public class OrderCreateViewModel
    {
        public int ClientId {  get; set; }

        public List<OrderItemCreateViewModel> Items { get; set; } = [];
    }
}
