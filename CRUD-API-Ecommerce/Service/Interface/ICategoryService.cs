using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;

namespace CRUD_API_Ecommerce.Service.Interface
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryGetDTO>> Get(int page,int pageSize);
        Task<Category> GetById(Guid id);
        Task<CategoryDTO> Post(CategoryDTO newCategory);
        Task<CategoryDTO> Put(Guid id, CategoryDTO newCategory);
        Task<Category> Delete(Guid id);

    }
}
