using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Collateral.gAMSPro.Models;


namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<TSDB_EMPLOYEE>
    {
        public void Configure(EntityTypeBuilder<TSDB_EMPLOYEE> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_REQUEST>()
                .WithOne()
                .HasForeignKey(e => e.RecordManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.ExecEmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_EMPLOYEE_CLUSTER>()
                .WithOne()
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ExecEmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_TIME_OFF>()
                .WithOne()
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}