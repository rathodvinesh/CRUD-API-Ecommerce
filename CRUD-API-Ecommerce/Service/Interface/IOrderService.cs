using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;

namespace CRUD_API_Ecommerce.Service.Interface
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> Get(int page,int pageSize);
        Task<Order> GetById(Guid id);
        Task<Order> Post(OrderCreateDTO newProduct);
        Task<Order> Update(Guid id, OrderCreateDTO updateProduct);
        Task<Order> Delete(Guid id);
    }
}
