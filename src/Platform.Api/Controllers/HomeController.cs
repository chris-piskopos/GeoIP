using Microsoft.AspNetCore.Mvc;
using Platform.Shared.Extensions;

namespace Platform.Api.Controllers;

[ApiController]
[Route("")]
public class HomeController(ILogger<HomeController> logger) : ControllerBase
{
    private readonly ILogger<HomeController> logger = logger;

    [HttpGet()]
    public async Task<IActionResult> Index()
    {
        var assemblyInfo = GetType().Assembly.GetAssemblyInfo();
        var info = new { assemblyInfo.Product, assemblyInfo.Version };
        var result = await Task.FromResult(info);
        return Ok(result);
    }

    [HttpGet("Api/Info")]
    public async Task<IActionResult> ApiInfo()
    {
        var assemblyInfo = GetType().Assembly.GetAssemblyInfo();
        var result = await Task.FromResult(assemblyInfo);
        logger.LogInformation("Scheduler Information: {result}", result);
        return Ok(result);
    }
}
