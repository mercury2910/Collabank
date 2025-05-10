using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ActionConfiguration : IEntityTypeConfiguration<TSDB_ACTION>
    {
        public void Configure(EntityTypeBuilder<TSDB_ACTION> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ActionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_REASON>()
                .WithOne()
                .HasForeignKey(e => e.ActionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_ACTION>()
                .WithOne()
                .HasForeignKey(e => e.ActionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
            .HasMany<TSDB_ACTION_ROLE>()
            .WithOne()
            .HasForeignKey(e => e.ActionId)
            .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
