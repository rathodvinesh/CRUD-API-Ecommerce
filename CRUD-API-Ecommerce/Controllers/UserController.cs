using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_Ecommerce.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/[controller]/v1/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        //[Authorize(Roles = "admin")]
        public async Task<IActionResult> Get(int page = 1,int pageSize = 10)
        {
            var res = await _service.Get(page,pageSize);
            if (res == null) return BadRequest("No users available");
           
            return Ok(res);
        }

        //[Authorize(Roles = "admin")]
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _service.GetById(id);

            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        //[HttpPost]
        //public async Task<ActionResult<UserDTO>> Add([FromBody] UserDTO newUser)
        //{
        //    var user = MapToUser(newUser);
        //    //{
        //    //    UserId = Guid.NewGuid(),
        //    //    Name = newUser.Name,
        //    //    Email = newUser.Email,
        //    //    PasswordHash = newUser.PasswordHash,
        //    //    Role = newUser.Role,
        //    //    CreatedAt = newUser.CreatedAt,
        //    //}
        //    //;
        //    //user.UserId = Guid.NewGuid();
        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();
        //    return CreatedAtAction(nameof(Get),new { userId = user.UserId},MapToDTO(user));
        //    //return CreatedAtAction(nameof(Get),newUser);
        //}

        //[Authorize]

        //[Authorize(Roles = "admin")]
        
        [HttpPut]
        [Route("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, UserUpdateDTO updateUser)
        {
            var user =await _service.Update(id, updateUser);
            if (user == null) return BadRequest("User Not FOund");
            return Ok(user);
        }

        //[Authorize(Roles ="admin")]
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var del =await _service.Delete(id);
            if (!del) return BadRequest("User not found"); 
            //return user;
            return NoContent();
        }

        //private UserDTO MapToDTO(User user)
        //{
        //    return new UserDTO
        //    {
        //        Name = user.Name,
        //        Email = user.Email,
        //        PasswordHash = user.PasswordHash,
        //        Role = user.Role,
        //        CreatedAt = user.CreatedAt,
        //    };
        //}

        //private User MapToUser(UserDTO user)
        //{
        //    return new User
        //    {
        //        Name = user.Name,
        //        Email = user.Email,
        //        PasswordHash = user.PasswordHash,
        //        Role = user.Role,
        //        CreatedAt = user.CreatedAt,
        //    };
        //}

        //private void MapToEntity(UserDTO dto,User entity)
        //{
        //    entity.Name = dto.Name;
        //    entity.Email = dto.Email;
        //    entity.PasswordHash = dto.PasswordHash;
        //    entity.Role = dto.Role;
        //    entity.CreatedAt = dto.CreatedAt;
        //}

    }
}
