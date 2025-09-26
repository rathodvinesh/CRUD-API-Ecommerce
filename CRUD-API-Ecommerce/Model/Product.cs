using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CRUD_API_Ecommerce.Model
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        [Required]
        [ForeignKey("CategoryId")]
        public Guid CategoryId { get; set; }

        [JsonIgnore]
        public Category Category { get; set; }
        public Guid CreatedByUser { get; set; }
        //public User User { get; set; }
        public bool IsDeleted { get; set; } = false; 

        //public Guid ProductId { get; set; }
        //public string Name { get; set; }
        //public string Description { get; set; }

        //public decimal Price { get; set; } 
        //public int StockQuantity { get; set; }
        //public Guid CategoryId { get; set; }
        //public Category Category { get; set; }
    }
}
