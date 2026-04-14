using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Lab2;


public class Echo
{
    private readonly ILogger _logger;

    public Echo(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<Echo>();
    }

    [Function("Echo")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "text/plain; charset=utf-8");

        using var reader = new StreamReader(req.Body);
        string requestBody = await reader.ReadToEndAsync();

        await response.WriteStringAsync(requestBody);

        return response;
    }
}
