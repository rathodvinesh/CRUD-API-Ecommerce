namespace CRUD_API_Ecommerce.DTO
{
    public class UserDTO
    {
        public string Name { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required string Role { get; set; } = "user";
    }
}
