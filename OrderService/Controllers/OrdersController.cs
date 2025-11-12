using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;


namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new();
        private readonly ProductApiClient _productApiClient;
        private readonly ILogger<OrdersController> _logger;


        public OrdersController(ProductApiClient productApiClient, ILogger<OrdersController> logger)
        {
            _productApiClient = productApiClient;
            _logger = logger;
        }


        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll() => Ok(_orders);


        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] CreateOrderDto dto)
        {
            if (dto.Quantity <= 0) return BadRequest("Quantity must be > 0.");


            var product = await _productApiClient.GetProductByIdAsync(dto.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found.", dto.ProductId);
                return BadRequest($"Product with id {dto.ProductId} not found.");
            }


            var total = dto.Quantity * product.Price;
            var newOrder = new Order
            {
                Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                TotalPrice = total
            };


            _orders.Add(newOrder);
            return CreatedAtAction(nameof(GetAll), new { id = newOrder.Id }, newOrder);
        }
    }
}