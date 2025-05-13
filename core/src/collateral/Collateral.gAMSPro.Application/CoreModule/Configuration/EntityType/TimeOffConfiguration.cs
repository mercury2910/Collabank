using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class TimeOffConfiguration : IEntityTypeConfiguration<TSDB_TIME_OFF>
    {
        public void Configure(EntityTypeBuilder<TSDB_TIME_OFF> modelBuilder)
        {
            // modelBuilder
            //     .HasMany<TSDB_PROCESS_HISTORY>()
            //     .WithOne()
            //     .HasForeignKey(e => e.ReasonId)
            //     .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
