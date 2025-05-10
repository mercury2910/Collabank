using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ReasonConfiguration : IEntityTypeConfiguration<TSDB_REASON>
    {
        public void Configure(EntityTypeBuilder<TSDB_REASON> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ReasonId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
