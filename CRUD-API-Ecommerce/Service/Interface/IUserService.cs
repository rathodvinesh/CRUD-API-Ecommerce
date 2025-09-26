using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_API_Ecommerce.Service.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<User>> Get(int page,int pageSize);
        Task<User> GetById(Guid id);
        Task<UserUpdateDTO> Update(Guid id, UserUpdateDTO userDto);
        Task<bool> Delete(Guid id);
    }
}
