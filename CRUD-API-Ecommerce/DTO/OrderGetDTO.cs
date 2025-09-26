namespace CRUD_API_Ecommerce.DTO
{
    public class OrderGetDTO
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public ICollection<OrderItemReadDTO> OrderItems { get; set; }
    }
}
