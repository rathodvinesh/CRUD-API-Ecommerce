namespace CRUD_API_Ecommerce.DTO
{
    public class OrderItemCreateDTO
    {
            public Guid ProductId { get; set; }
            public int Quantity { get; set; }
            public int UnitPrice { get; set; }
        }
    
}
