namespace CRUD_API_Ecommerce.Model
{
    public class OrderItem
    {
        public Guid OrderItemId { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId {  get; set; }
        public Order Order { get; set; }
        public Product Product {  get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
