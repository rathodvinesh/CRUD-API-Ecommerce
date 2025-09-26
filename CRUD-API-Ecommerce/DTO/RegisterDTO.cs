using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CRUD_API_Ecommerce.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } // Not PasswordHash—hash on the server!

        [DefaultValue("user")] // Optional: set default role in your controller if needed
        public string Role { get; set; }
    }
}
