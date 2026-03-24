using Microsoft.AspNetCore.Mvc;
namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> Products =
        [
       new Product(1, "Laptop", 1200.00m),
        new Product(2, "Mouse", 25.50m),
        new Product(3, "Keyboard", 45.00m)
        ];

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
            => Ok(Products);

        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            return product is null ? NotFound() : Ok(product);
        }
    }
}
public record Product(int Id, string Name, decimal Price);