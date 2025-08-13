using Consumer.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Consumer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public string providerUrl = "http://localhost:5006/math/sum"; // Provider API URL

        public MathController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpPost("sum-multiply")]
        public async Task<IActionResult> SumAndMultiply([FromBody] NumbersRequest request)
        {
            var client = new HttpClient();
            var requestToSend = new HttpRequestMessage(HttpMethod.Post, providerUrl);

            // Serialize the DTO values into the same JSON structure
            var contentJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                Number1 = request.Number1,
                Number2 = request.Number2
            });

            requestToSend.Content = new StringContent(contentJson, System.Text.Encoding.UTF8, "application/json");

            var response = await client.SendAsync(requestToSend);

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Error calling Provider API");

            var providerResult = await response.Content.ReadFromJsonAsync<ProviderResponse>();

            var result = providerResult.Result * 2;
            return Ok(new { result });
        }
    }

}
