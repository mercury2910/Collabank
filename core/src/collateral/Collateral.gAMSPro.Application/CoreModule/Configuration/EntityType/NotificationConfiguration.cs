using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class NotificationConfiguration : IEntityTypeConfiguration<TSDB_NOTIFICATION>
    {
        public void Configure(EntityTypeBuilder<TSDB_NOTIFICATION> modelBuilder)
        {
            modelBuilder
                .HasIndex(n => n.OneSignalId)
                .IsUnique();
        }
    }
}