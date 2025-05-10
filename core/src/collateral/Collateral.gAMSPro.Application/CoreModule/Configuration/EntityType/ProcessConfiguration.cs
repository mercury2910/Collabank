using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ProcessConfiguration : IEntityTypeConfiguration<TSDB_PROCESS>
    {
        public void Configure(EntityTypeBuilder<TSDB_PROCESS> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ProcessId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_REQUEST>()
                .WithOne()
                .HasForeignKey(e => e.ProgressId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
