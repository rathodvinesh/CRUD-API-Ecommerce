using CRUD_API_Ecommerce.Data;
using CRUD_API_Ecommerce.DTO;
using CRUD_API_Ecommerce.Model;
using CRUD_API_Ecommerce.Service.Interface;
using Microsoft.EntityFrameworkCore;

namespace CRUD_API_Ecommerce.Service
{
    public class OrderService:IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order> Delete(Guid id)
        {
            var order = await _context.Orders
                .Include(i => i.OrderItems)
                .FirstOrDefaultAsync(i => i.OrderId == id);
            if (order == null) return null;

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<IEnumerable<Order>> Get(int page,int pageSize)
        {
            var totalCount = _context.Orders.Count();
            var totalPages = (int)(Math.Ceiling((decimal)totalCount / page));
            var orders = await _context.Orders
                    .Where(i => !i.IsDeleted)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            return orders;

        }

        public async Task<Order> GetById(Guid id)
        {
            var order = await _context.Orders
                .Include(i => i.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null) return null;

            return order;
        }

        public async Task<Order> Post(OrderCreateDTO orderDto)
        {
            var order = new Order
            {
                UserId = orderDto.UserId,
                OrderedAt = DateTime.UtcNow,
                OrderItems = new List<OrderItem>(),
            };

            //For map
            foreach (var itemDto in orderDto.OrderItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice
                };
                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> Update(Guid id, OrderCreateDTO orderDto)
        {
            var order = await _context.Orders
                    .Include(i => i.OrderItems)
                    .FirstOrDefaultAsync(i => i.OrderId == id);


            order.UserId = orderDto.UserId;

            //order.OrderItems.Clear();

            foreach (var itemOrder in orderDto.OrderItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = itemOrder.ProductId,
                    Quantity = itemOrder.Quantity,
                    UnitPrice = itemOrder.UnitPrice
                };
                order.OrderItems.Add(orderItem);
            }

            order.TotalAmount = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);

            //_context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }
}
