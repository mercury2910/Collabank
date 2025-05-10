using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ProcessStepConfiguration : IEntityTypeConfiguration<TSDB_PROCESS_STEP>
    {
        public void Configure(EntityTypeBuilder<TSDB_PROCESS_STEP> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_ACTION>()
                .WithOne()
                .HasForeignKey(e => e.StepId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.ProgressId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.StepId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_REQUESTTYPE>()
                .WithOne()
                .HasForeignKey(e => e.StepId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
