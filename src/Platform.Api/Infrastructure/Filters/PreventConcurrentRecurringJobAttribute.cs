using Hangfire;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Server;

namespace Platform.Api.Infrastructure.Filters;

public class PreventConcurrentRecurringJobAttribute : JobFilterAttribute, IClientFilter, IServerFilter
{
    public void OnCreating(CreatingContext context)
    {
        var jobs = JobStorage.Current.GetMonitoringApi().ProcessingJobs(0, 100);
        if (jobs.Any(x => x.Value.Job.Type == context.Job.Type && string.Join(".", x.Value.Job.Args) == string.Join(".", context.Job.Args)))
            context.Canceled = true;
    }

    public void OnCreated(CreatedContext context) { }

    public void OnPerforming(PerformingContext context) { }

    public void OnPerformed(PerformedContext context) { }
}
