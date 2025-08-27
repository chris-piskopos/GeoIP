namespace Platform.Api.Infrastructure.Data;

public class Job
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime Date { get; set; }

    public ICollection<JobProcess> JobProcesses { get; set; } = [];
}

public class JobProcess
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public required string IP { get; set; }
    public required string Status { get; set; }

    public Job Job { get; set; } = null!;
}
