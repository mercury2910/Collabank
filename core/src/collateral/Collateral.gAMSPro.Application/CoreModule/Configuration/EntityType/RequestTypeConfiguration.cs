using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class RequestTypeConfiguration : IEntityTypeConfiguration<TSDB_REQUESTTYPE>
    {
        public void Configure(EntityTypeBuilder<TSDB_REQUESTTYPE> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.ReqTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_HISTORY>()
                .WithOne()
                .HasForeignKey(e => e.ReqTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .HasMany<TSDB_PROCESS_STEP_REQUESTTYPE>()
                .WithOne()
                .HasForeignKey(e => e.ReqTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.
                Property(e => e.StepOrder).HasConversion(
                v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                v => JsonConvert.DeserializeObject<List<int>>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));
        }
    }
}
