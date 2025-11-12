using Microsoft.AspNetCore.Mvc;
using ProductService.Models;


namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> _products = new()
{
new Product { Id = 1, Name = "Apple", Price = 10.0 },
new Product { Id = 2, Name = "Banana", Price = 5.0 },
new Product { Id = 3, Name = "Carrot", Price = 2.5 }
};


        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll() => Ok(_products);


        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return Ok(p);
        }


        [HttpPost]
        public ActionResult<Product> Create(Product product)
        {
            var nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            product.Id = nextId;
            _products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
    }
}