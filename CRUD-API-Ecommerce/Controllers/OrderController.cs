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
    [Authorize(Roles ="user ,admin")]
    [Route("api/[controller]/v1/[action]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        //[Authorize(Roles = "user")]
        // GET: api/<OrderController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> Get(int page=1,int pageSize=10)
        {
            var orders = await _service.Get(page,pageSize);
            if (orders == null) { return NotFound("Order Not found"); }
            return Ok(orders);
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(Guid id)
        {
            var order = await _service.GetById(id); 

            if(order == null) return NotFound();
            return order;
        }

        //[Authorize(Roles = "user")]
        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] OrderCreateDTO orderDto)
        {
            if (orderDto == null) return BadRequest("Order data is required");

            //create new order
           var order = await _service.Post(orderDto);
            if (order == null) return BadRequest("No orders");

            return CreatedAtAction(nameof(Get),new {id =  order.OrderId},order);
        }

        //[Authorize(Roles = "user")]
        // PUT api/<OrderController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(Guid id, [FromBody] OrderCreateDTO orderDto)
        {
            var order = await _service.Update(id, orderDto);
            if (order == null) return NotFound("No id present");

            return Ok(orderDto);

        }

        //[Authorize(Roles = "user")]
        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<OrderGetDTO>> Delete(Guid id)
        {
            var order = await _service.Delete(id);
            if (order == null) return BadRequest("No id found");


            return NoContent();
        }
    }
}
