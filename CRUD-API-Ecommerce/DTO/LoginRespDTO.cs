namespace CRUD_API_Ecommerce.Model
{
    public class LoginRespDTO
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
    }
}
