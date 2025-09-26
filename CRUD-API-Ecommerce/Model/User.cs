using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_API_Ecommerce.Model
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [PasswordPropertyText]
        public string PasswordHash { get; set; }
        [Required, StringLength(100)]
        public string Role { get; set; } = "user";
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<Order> Orders  { get; set; }    
   }
}
