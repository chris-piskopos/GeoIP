using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Platform.Api.Infrastructure.Data;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasMany(x => x.JobProcesses)
            .WithOne(x => x.Job)
            .HasForeignKey(x => x.JobId)
            .IsRequired();
    }
}

public class JobProcessConfiguration : IEntityTypeConfiguration<JobProcess>
{
    public void Configure(EntityTypeBuilder<JobProcess> builder)
    {
        builder.HasKey(x => x.Id);
    }
}
