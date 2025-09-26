namespace CRUD_API_Ecommerce.DTO
{
    public class UserUpdateDTO
    {
        public string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
    }
}
