using GSOFTcore.gAMSPro.Web.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System.IO;
using Serilog;
using System;
using Microsoft.Extensions.Configuration;
using GSOFTcore.gAMSPro.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GSOFTcore.gAMSPro.Web.Startup
{
    public class Program
    {
        [Obsolete]
        public static void Main(string[] args)
        {
            CurrentDirectoryHelpers.SetCurrentDirectory();

            var host = CreateWebHostBuilder(args).Build();

            try
            {
                Log.Information("Starting up the application");
                host.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "The application failed to start correctly");
            }
            finally
            {
                Log.Information("Shutting down the application");
                Log.CloseAndFlush();
            }

        }


        [Obsolete]
        public static IWebHostBuilder CreateWebHostBuilder(string[] args)
        {
            return new WebHostBuilder()
                .UseKestrel(opt =>
                {
                    opt.AddServerHeader = false;
                    opt.Limits.MaxRequestLineSize = 16 * 1024;
                })
                .UseContentRoot(Directory.GetCurrentDirectory())
                .ConfigureLogging((context, logging) =>
                {
                    logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
                })
                .UseIIS()
                .UseIISIntegration()
                .UseStartup<Startup>();

        }
    }
}