using Collateral.gAMSPro.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;


namespace collateral.gAMSPro.CoreModule.Configuration.EntityType
{
    public class RequestConfiguration : IEntityTypeConfiguration<TSDB_REQUEST>
    {
        public void Configure(EntityTypeBuilder<TSDB_REQUEST> modelBuilder)
        {
            modelBuilder
                .HasMany<TSDB_PROCESS>()
                .WithOne()
                .HasForeignKey(e => e.ReqId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.
                Property(e => e.ReqTypeOrder).HasConversion(
                v => JsonConvert.SerializeObject(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                v => JsonConvert.DeserializeObject<List<int>>(v, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }));
        }
    }
}
