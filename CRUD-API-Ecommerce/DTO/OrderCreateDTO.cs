namespace CRUD_API_Ecommerce.DTO
{
    public class OrderCreateDTO
    {
        public Guid UserId { get; set; }
        public ICollection<OrderItemCreateDTO> OrderItems { get; set; }
    }
}
