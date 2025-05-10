using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace GSOFTcore.gAMSPro.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class gAMSProDbContextFactory : IDesignTimeDbContextFactory<gAMSProDbContext>
    {
        public gAMSProDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<gAMSProDbContext>();
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder(), addUserSecrets: true);
            gAMSProDbContextConfigurer.Configure(builder, configuration.GetConnectionString(gAMSProConsts.ConnectionStringName));
            return new gAMSProDbContext(builder.Options);
        }
    }
}