using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Collateral.gAMSPro.Models;


namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class UnitConfiguration : IEntityTypeConfiguration<TSDB_UNIT>
    {
        public void Configure(EntityTypeBuilder<TSDB_UNIT> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_EMPLOYEE>()
                .WithOne()
                .HasForeignKey(e => e.UnitId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_REQUEST>()
                .WithOne()
                .HasForeignKey(e => e.ReqUnitId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_UNIT_CLUSTER>()
                .WithOne()
                .HasForeignKey(e => e.UnitId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.ExecUnitId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ReqUnitId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ExecUnitId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
