using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController:ControllerBase    
    {
        private static readonly List<Order> Orders =
    [
        new Order(1, 1, 2, 1),
        new Order(2, 2, 1, 2),
        new Order(3, 3, 3, 1)
    ];

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll()
            => Ok(Orders);

        [HttpGet("{id:int}")]
        public ActionResult<Order> GetById(int id)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            return order is null ? NotFound() : Ok(order);
        }
    }
}

public record Order(int Id, int CustomerId, int ProductId, int Quantity);