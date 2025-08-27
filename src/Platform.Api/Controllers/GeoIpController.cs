using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Platform.Api.Services;

namespace Platform.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class GeoIpController(IGeoIpService geoIpService,
    IBackgroundJobClient jobClient) : ControllerBase
{
    private readonly IGeoIpService geoIpService = geoIpService;
    private readonly IBackgroundJobClient jobClient = jobClient;

    [HttpGet("geolocation")]
    public async Task<IActionResult> GetGeolocation([FromQuery] string ipAddress)
    {
        var result = await geoIpService.GetGeolocation(ipAddress);
        return Ok(result);
    }

    [HttpGet("geolocations/{jobid}")]
    public async Task<IActionResult> GetGeolocationsProcess(int jobid)
    {
        var result = await geoIpService.GetGeolocationsProcess(jobid);
        return Ok(result);
    }

    [HttpPost("geolocations")]
    public async Task<IActionResult> RunGeolocations([FromBody] List<string> ipAddresses)
    {
        var jobId = jobClient.Enqueue(() => geoIpService.RunGeolocations(ipAddresses, null!));
        var baseAddress = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";
        var url = await Task.FromResult($"{baseAddress}/geoip/geolocations/{jobId}");
        return Ok(url);
    }
}
