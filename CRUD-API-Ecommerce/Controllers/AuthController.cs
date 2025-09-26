using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Data;
using Microsoft.AspNetCore.Mvc;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Service.Interface;

namespace CRUD_API_Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _service;

        public AuthController(ApplicationDbContext context, IAuthService service)
        {
            _context = context;
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDTO userDto)
        {

            var user = await _service.Register(userDto);

            if (user == null) return BadRequest("Something went wrong");

            return Ok("Registered");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginReqDTO userLogin)
        {
            var token = _service.Login(userLogin);
            if (token == null) return BadRequest("Invalid Credentials");
            return Ok(new {Token = token});
        }

        [HttpGet("Test")]
        public IActionResult Test()
        {
            throw new Exception("Cutom exception");
        }
    }
}




