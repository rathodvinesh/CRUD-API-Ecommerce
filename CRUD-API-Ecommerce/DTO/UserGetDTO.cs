namespace CRUD_API_Ecommerce.DTO
{
    public class UserGetDTO
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
