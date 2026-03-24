using Microsoft.AspNetCore.Mvc;

namespace CustomerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController:ControllerBase
    {
        private static readonly List<Customer> Customers =
    [
        new Customer(1, "Ana Pérez", "ana@mail.com"),
        new Customer(2, "Luis Gómez", "luis@mail.com"),
        new Customer(3, "María López", "maria@mail.com")
    ];

        [HttpGet]
        public ActionResult<IEnumerable<Customer>> GetAll()
            => Ok(Customers);

        [HttpGet("{id:int}")]
        public ActionResult<Customer> GetById(int id)
        {
            var customer = Customers.FirstOrDefault(c => c.Id == id);
            return customer is null ? NotFound() : Ok(customer);
        }
    }
}
public record Customer(int Id, string FullName, string Email);
