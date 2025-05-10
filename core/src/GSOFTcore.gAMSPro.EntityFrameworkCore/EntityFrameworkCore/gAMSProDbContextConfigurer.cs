using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace GSOFTcore.gAMSPro.EntityFrameworkCore
{
    public static class gAMSProDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<gAMSProDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<gAMSProDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}