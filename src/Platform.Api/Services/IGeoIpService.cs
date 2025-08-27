using Hangfire.Server;
using Platform.Api.Models;

namespace Platform.Api.Services;

public interface IGeoIpService
{
    Task<Geolocation> GetGeolocation(string ipAddress);
    Task<List<Geolocation>> GetGeolocations(List<string> ipAddresses);
    Task<List<string>> GetGeolocationsProcess(int jobId);
    Task RunGeolocations(List<string> ipAddresses, PerformContext context);
}
