using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ProcessHistoryConfiguration : IEntityTypeConfiguration<TSDB_PROCESS_HISTORY>
    {
        public void Configure(EntityTypeBuilder<TSDB_PROCESS_HISTORY> modelBuilder)
        {
            modelBuilder
                .HasOne<TSDB_PROCESS_FILE>()
                .WithOne()
                .HasForeignKey<TSDB_PROCESS_FILE>(e => e.ProcessHistoryId)
                .OnDelete(DeleteBehavior.NoAction);
            /*
            modelBuilder
                .HasMany<TSDB_PROCESS_FILE>()
                .WithOne()
                .HasForeignKey(e => e.ProcessHistoryId)
                .OnDelete(DeleteBehavior.NoAction);
            */
        }
    }
}
