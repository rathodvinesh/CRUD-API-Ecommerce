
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
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        // GET: api/<ProductController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get(int page=1, int pageSize=10)
        {
            var products = await _service.Get(page,pageSize);

            if (products == null) return BadRequest("No products found");
            return Ok(products);
        }

        [AllowAnonymous]
        // GET api/<ProductController>/5
        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var product = await _service.GetById(id);
            if (product == null) return NotFound("No product listed");
            return Ok(product);
        }

        [Authorize(Roles ="admin")]
        // POST api/<ProductController>
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ProductDTO newProduct)
        {
            var products = await _service.Post(newProduct);
            if (products == null) return BadRequest("No products found");
            return Ok(products);
        }

        [Authorize(Roles = "admin")]
        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> Put(Guid id, [FromBody] ProductDTO updateProduct)
        {
            var product = await _service.Update(id, updateProduct);
            if (product == null) return NotFound("No products to update");
            return Ok(updateProduct);
        }

        [Authorize(Roles="admin")]
        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var product = await _service.Delete(id);
            if (product == null) return NotFound("Not Found product");
            return NoContent();
        }
    }
}
