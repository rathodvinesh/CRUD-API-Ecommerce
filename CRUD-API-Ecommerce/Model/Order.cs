using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRUD_API_Ecommerce.Model
{
    public class Order
    {
        public Guid OrderId {  get; set; }
        public DateTime OrderedAt { get; set; }
        public double TotalAmount { get; set; }
        public bool Status { get; set; }
        public Guid UserId {  get; set; }
        public User User { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
