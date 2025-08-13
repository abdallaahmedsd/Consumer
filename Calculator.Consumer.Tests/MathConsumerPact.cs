using PactNet;
using PactNet.Matchers;
using Xunit;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Consumer.Dtos;
using Microsoft.AspNetCore.Mvc;

public class MathConsumerPact
{
    [Fact]
    public async Task SumMultiply_ConsumerContractTest()
    {
        var pact = Pact.V3("MathConsumer", "MathProvider", new PactConfig())
            .WithHttpInteractions();

        // Mock interaction for the Provider endpoint
        pact.UponReceiving("A request to sum two numbers by Provider")
            .WithRequest(HttpMethod.Post, "/math/sum")
            .WithJsonBody(new { Number1 = 2, Number2 = 3 })
            .WillRespond()
            .WithStatus(200)
            .WithJsonBody(new { result = 5 });

        await pact.VerifyAsync(async ctx =>
        {
            // Create HttpClient WITHOUT BaseAddress
            var httpClient = new HttpClient();

            // Create Consumer controller instance and set absolute URL
            var consumerController = new Consumer.Controllers.MathController(httpClient)
            {
                providerUrl = new Uri(ctx.MockServerUri, "math/sum").ToString()
            };

            // Call the Consumer endpoint directly
            var actionResult = await consumerController.SumAndMultiply(
                new NumbersRequest { Number1 = 2, Number2 = 3 }
            );

            // Extract the value safely from ActionResult
            var okResult = actionResult as OkObjectResult;
            Assert.NotNull(okResult);

            var resultObject = okResult.Value;
            var resultProperty = resultObject.GetType().GetProperty("result");
            var resultValue = (int)resultProperty.GetValue(resultObject);

            Assert.Equal(10, resultValue); // 5 * 2 = 10
        });
    }
}