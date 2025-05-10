using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class StatusConfiguration : IEntityTypeConfiguration<TSDB_STATUS>
    {
        public void Configure(EntityTypeBuilder<TSDB_STATUS> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP>()
                .WithOne()
                .HasForeignKey(e => e.InitialStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_ACTION>()
                .WithOne()
                .HasForeignKey(e => e.StatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_ACTION>()
                .WithOne()
                .HasForeignKey(e => e.PostStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.PreStatusId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.PostStatusId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
