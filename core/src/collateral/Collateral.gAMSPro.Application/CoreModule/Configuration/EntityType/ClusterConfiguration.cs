using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Collateral.gAMSPro.Models;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class ClusterConfiguration : IEntityTypeConfiguration<TSDB_CLUSTER>
    {
        public void Configure(EntityTypeBuilder<TSDB_CLUSTER> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_UNIT_CLUSTER>()
                .WithOne()
                .HasForeignKey(e => e.ClusterId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_EMPLOYEE_CLUSTER>()
                .WithOne()
                .HasForeignKey(e => e.ClusterId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_REQUEST>()
                .WithOne()
                .HasForeignKey(e => e.ExecUnitId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
