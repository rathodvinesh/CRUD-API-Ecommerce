using System.Text.Json.Serialization;

namespace CRUD_API_Ecommerce.Model
{
    public class Category
    {
        public Guid CategoryId { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; } = false;
        //[JsonIgnore]
        public List<Product> Products { get; set; }
    }
}
