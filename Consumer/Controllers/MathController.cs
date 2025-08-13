using Consumer.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Consumer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly string _providerUrl = "http://localhost:5192/math/sum"; // Provider API URL

        public MathController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpPost("sum-multiply")]
        public async Task<IActionResult> SumAndMultiply([FromBody] NumbersRequest request)
        {
            // Call the Provider
            var response = await _httpClient.PostAsJsonAsync(_providerUrl, request);
            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Error calling Provider API");

            var providerResult = await response.Content.ReadFromJsonAsync<ProviderResponse>();

            // Multiply by 2
            var result = providerResult.Result * 2;
            return Ok(new { result });
        }
    }
}
