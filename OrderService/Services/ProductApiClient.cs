using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;


namespace OrderService.Services
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }
    }


    public class ProductApiClient
    {
        private readonly HttpClient _client;
        public ProductApiClient(HttpClient client) => _client = client;


        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var response = await _client.GetAsync($"api/products/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
    }
}