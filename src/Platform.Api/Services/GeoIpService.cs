using System.Diagnostics;
using Hangfire.Server;
using Microsoft.EntityFrameworkCore;
using Platform.Shared.Extensions;
using Platform.Api.Configuration;
using Platform.Api.Infrastructure.Data;
using Platform.Api.Infrastructure.Extensions;
using Platform.Api.Models;

namespace Platform.Api.Services;

public class GeoIpService(ILogger<GeoIpService> logger, ApiSettings apiSettings,
    HttpClient client, AppDbContext db) : IGeoIpService
{
    private readonly ILogger<GeoIpService> logger = logger;
    private readonly ApiSettings apiSettings = apiSettings;
    private readonly HttpClient client = client;
    private readonly AppDbContext db = db;

    public async Task<Geolocation> GetGeolocation(string ipAddress)
    {
        try
        {
            client.BaseAddress ??= new Uri(apiSettings.BaseAddress);

            var url = $"{ipAddress}?access_key={apiSettings.ApiKey}";

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = content.Deserialize<Geolocation>();

            return result!;
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            throw;
        }
    }

    public async Task<List<Geolocation>> GetGeolocations(List<string> ipAddresses)
    {
        var geolocationList = new List<Geolocation>();

        foreach (var ipAddress in ipAddresses)
        {
            var geolocation = await GetGeolocation(ipAddress);
            geolocationList.Add(geolocation);
        }

        return geolocationList;
    }

    public async Task<List<string>> GetGeolocationsProcess(int jobId)
    {
        var messages = new List<string>();

        var jobProcesses = await db.JobProcesses
            .Where(x => x.JobId == jobId).ToListAsync();

        foreach (var process in jobProcesses)
        {
            var message = $"IP: {process.IP}, Status: {process.Status}";
            messages.Add(message);
        }

        return messages;
    }

    public async Task RunGeolocations(List<string> ipAddresses, PerformContext context)
    {
        try
        {
            var jobId = Convert.ToInt32(context.BackgroundJob.Id);

            var job = new Job { Id = jobId, Name = $"Job{jobId}", Date = DateTime.Now };
            await db.Jobs.AddAsync(job);
            await db.SaveChangesAsync();

            var sw = new Stopwatch();
            sw.Start();

            var count = ipAddresses.Count;

            foreach (var (ipAddress, index) in ipAddresses.WithIndex())
            {
                var geolocation = await GetGeolocation(ipAddress);

                var estimatedTime = sw.GetEstimatedTime(index, count).ToString();

                var status = $"{index + 1}/{count}, {estimatedTime}";

                var jobProcess = new JobProcess
                {
                    JobId = jobId,
                    IP = ipAddress,
                    Status = status
                };

                await db.AddAsync(jobProcess);
                await db.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            throw;
        }
    }
}
