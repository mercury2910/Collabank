using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class LocationConfiguration : IEntityTypeConfiguration<TSDB_LOCATION>
    {
        public void Configure(EntityTypeBuilder<TSDB_LOCATION> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
