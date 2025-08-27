using Microsoft.EntityFrameworkCore;

namespace Platform.Api.Infrastructure.Data;

public class AppDbContextInitializer(ILogger<AppDbContextInitializer> logger, AppDbContext db)
{
    private readonly ILogger<AppDbContextInitializer> logger = logger;
    private readonly AppDbContext db = db;

    public async Task InitialiseAsync()
    {
        try
        {
            if (db.Database.IsRelational())
                await db.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initialising the database");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedJobsAsync();
            await SeedJobProcessesAsync();
            db.ChangeTracker.Clear();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedJobsAsync()
    {
        if (await db.Jobs.AnyAsync()) return;

        logger.LogInformation("Seeding jobs...");

        var jobs = new[]
        {
            new Job { Name = "Job1", Date = DateTime.Now },
        };

        await db.Jobs.AddRangeAsync(jobs);
        await db.SaveChangesAsync();
    }

    private async Task SeedJobProcessesAsync()
    {
        if (await db.JobProcesses.AnyAsync()) return;

        logger.LogInformation("Seeding Job Processes...");

        var job = await db.Jobs.FirstOrDefaultAsync();

        var jobProcesses = new[]
        {
            new JobProcess { JobId = job!.Id, IP = "0.0.0.0", Status = "0/0" },
        };

        await db.JobProcesses.AddRangeAsync(jobProcesses);
        await db.SaveChangesAsync();
    }
}
