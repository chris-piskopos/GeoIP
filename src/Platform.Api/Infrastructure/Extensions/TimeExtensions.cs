using System.Diagnostics;

namespace Platform.Api.Infrastructure.Extensions;

public static class TimeExtensions
{
    /// <summary>
    /// Gets estimated time on completion. 
    /// </summary>
    /// <param name="sw"></param>
    /// <param name="counter"></param>
    /// <param name="counterGoal"></param>
    /// <returns>TimeSpan</returns>
    public static TimeSpan GetEstimatedTime(this Stopwatch sw, int counter, int counterGoal)
    {
        if (counter == 0) return TimeSpan.Zero;
        float elapsedMin = ((float)sw.ElapsedMilliseconds / 1000) / 60;
        float minLeft = (elapsedMin / counter) * (counterGoal - counter);
        TimeSpan ret = TimeSpan.FromMinutes(minLeft);
        return ret;
    }
}
