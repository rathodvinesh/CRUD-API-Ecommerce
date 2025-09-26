using CRUD_API_Ecommerce.Model;

namespace CRUD_API_Ecommerce.DTO
{
    public class ProductDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public Guid CategoryId { get; set; }
        public Guid CreatedByUser { get; set; }
    }
}
