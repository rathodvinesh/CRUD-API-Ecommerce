namespace CRUD_API_Ecommerce.DTO
{
    public class OrderItemReadDTO
    {
            public Guid OrderItemId { get; set; }
            public Guid ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public int UnitPrice { get; set; }
  

    }
}
