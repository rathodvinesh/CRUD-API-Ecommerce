using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;

namespace CRUD_API_Ecommerce.Service.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> Get(int page,int pageize);
        Task<Product> GetById(Guid id);
        Task<ProductDTO> Post(ProductDTO newProduct);
        Task<ProductDTO> Update(Guid id, ProductDTO updateProduct);
        Task<Product> Delete ( Guid id);
    }
}
