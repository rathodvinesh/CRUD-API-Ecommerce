
using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CRUD_API_Ecommerce.Controllers
{
    [Route("api/[controller]/v1/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController( ICategoryService service)
        {
            _service = service;
        }

        //[Authorize]
        [AllowAnonymous]
        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryGetDTO>>> Get(int page=1, int pageSize=10)
        {
            var cat = await _service.Get(page,pageSize);

            if (cat == null) return BadRequest("No data found");

            return Ok(cat);
        }

        //[Authorize]
        [AllowAnonymous]
        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetProducts(Guid id)
        {
            var categoriesToGet =await _service.GetById(id);

            if (categoriesToGet==null) return Ok("No products Found");
            //var categoriesToShow = 
            return Ok(categoriesToGet);
        }

        [Authorize(Roles = "admin")]
        // POST api/<CategoryController>
        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> Post([FromBody] CategoryDTO newCategory)
        {
            var category = await _service.Post(newCategory);
            if (category == null) return BadRequest("Something went wrong");
            return CreatedAtAction(nameof(Get), category);
        }

        [Authorize(Roles ="admin")]
        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(Guid id, [FromBody] CategoryDTO value)
        {
            var category = await _service.Put(id, value);
            if (category == null) return BadRequest("No user found");
            return Ok(category);
        }

        [Authorize(Roles = "admin")]
        // DELETE api/<CategoryController>/5
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var category = await _service.Delete(id);
            if (category == null) return BadRequest("No data found");
            return NoContent();
        }
    }
}
