using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;

namespace CRUD_API_Ecommerce.Service.Interface
{
    public interface IAuthService
    {
        Task<UserDTO> Register(UserDTO userDto);
        string Login(LoginReqDTO loginDto);
    }
}
