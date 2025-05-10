using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Abp.AspNetCore;
using Abp.AspNetZeroCore.Web.Authentication.JwtBearer;
using Abp.Castle.Logging.Log4Net;
using Abp.Extensions;
using Abp.PlugIns;
using Castle.Facilities.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.EntityFrameworkCore;
using GSOFTcore.gAMSPro.Identity;
using GSOFTcore.gAMSPro.Web.Common;
using PaulMiami.AspNetCore.Mvc.Recaptcha;
using GSOFTcore.gAMSPro.Web.IdentityServer;
using GSOFTcore.gAMSPro.Web.Swagger;
using Stripe;
using ILoggerFactory = Microsoft.Extensions.Logging.ILoggerFactory;
using GraphQL.Server;
using GraphQL.Server.Ui.Playground;
using GSOFTcore.gAMSPro.Configure;
using GSOFTcore.gAMSPro.Schemas;
using GSOFTcore.gAMSPro.EntityFrameworkCore.ProcedureHelpers;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Abp.Net.Mail;
using Core.gAMSPro.CoreModule.Utils.EmailSenders;
using Microsoft.AspNetCore.HttpOverrides;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Permissions;
using Microsoft.Extensions.DependencyInjection.Extensions;
using STB.HDDT.EntityFramework;
using GSOFTcore.gAMSPro.Helper;
using GSOFTcore.gAMSPro.Heplers;
using GSOFTcore.gAMSPro.Core;
using gAMS_Collabank.Web.Services;
using Microsoft.OpenApi.Models;
using IdentityServer4.Configuration;
using Collateral.gAMSPro.Cache;
using Serilog;
using Collateral.gAMSPro.Web.Middleware;
using Hangfire.Redis.StackExchange;
using CloudinaryDotNet;
using Hangfire;
using GSOFTcore.gAMSPro.Authorization;
using Abp.Dependency;
using Abp.Hangfire;
//using Microsoft.AspNetCore.Mvc.Cors.Internal;//using Core.gAMSPro.CoreModule.CustomAspose;

namespace GSOFTcore.gAMSPro.Web.Startup
{
    public class Startup
    {
        private const string DefaultCorsPolicyName = "localhost";

        private readonly IConfigurationRoot _appConfiguration;
        private readonly IHostingEnvironment _hostingEnvironment;

        public Startup(IHostingEnvironment env)
        {
            _hostingEnvironment = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            //MVC
            services.AddMvc(options =>
            {
            }).SetCompatibilityVersion(CompatibilityVersion.Latest);

            services.AddSignalR(options => { options.EnableDetailedErrors = true; });

            //Configure CORS for angular2 UI
            services.AddCors(options =>
            {
                options.AddPolicy(DefaultCorsPolicyName, builder =>
                {
                    //App:CorsOrigins in appsettings.json can contain more than one address with splitted by comma.
                    builder
                        .WithOrigins(
                            // App:CorsOrigins in appsettings.json can contain more than one address separated by comma.
                            _appConfiguration["App:CorsOrigins"]
                                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                .Select(o => o.RemovePostFix("/"))
                                .ToArray()
                        )
                        .SetIsOriginAllowedToAllowWildcardSubdomains()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            IdentityRegistrar.Register(services);
            AuthConfigurer.Configure(services, _appConfiguration);

            services.AddScoped<IStoreProcedureProvider, StoreProcedureProvider>();


            //services.AddScoped<IGAMSProCommonDbContext, gAMSProDbContext>();

            //Identity server
            if (bool.Parse(_appConfiguration["IdentityServer:IsEnabled"]))
            {
                IdentityServerRegistrar.Register(services, _appConfiguration, options =>
                    options.UserInteraction = new UserInteractionOptions()
                    {
                        LoginUrl = "/UI/Login",
                        LogoutUrl = "/UI/LogOut",
                        ErrorUrl = "/Error"
                    });
            }

            if (WebConsts.SwaggerUiEnabled)
            {
                //Swagger - Enable this line and the related lines in Configure method to enable swagger UI
                ConfigureSwagger(services);


                ////Swagger - Enable this line and the related lines in Configure method to enable swagger UI
                //services.AddSwaggerGen(options =>
                //{
                //    options.SwaggerDoc("v2", new Info { Title = "gAMSPro API 2", Version = "v2" });
                //    options.DocInclusionPredicate((docName, description) => true);
                //    options.UseReferencedDefinitionsForEnums();
                //});
            }

            //Recaptcha
            services.AddRecaptcha(new RecaptchaOptions
            {
                SiteKey = _appConfiguration["Recaptcha:SiteKey"],
                SecretKey = _appConfiguration["Recaptcha:SecretKey"]
            });


            if (WebConsts.GraphQL.Enabled)
            {
                services.AddAndConfigureGraphQL();
            }

            services.AddScoped<IEmailSender, CoreEmailSender>();

            services.AddSession(options =>
            {
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromSeconds(86400);
                options.Cookie.HttpOnly = true;
                // Make the session cookie essential
                options.Cookie.IsEssential = true;
            });

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            });
            // bo sung phan code cua Tu (thuc tap)
            services.AddScoped<IRoleCommon, RoleCommon>();
            services.AddScoped<IPermissionAppHelper, PermissionAppHelper>();
            //services.AddScoped<IAsposeAppService1, AsposeAppService1>();
            //services.AddScoped<IReportExporter1, ReportExporter1>();
            //services.AddScoped<IAttachFileAppService1, AttachFileAppService1>();
            //services.AddScoped<IRoxyFileman1AppService, RoxyFilemanAppService>();
            services.TryAddSingleton<IClientConnection, ClientConnection>();
            services.AddScoped<IDetailLoggerHelper, DetailLoggerHelper>();
            services.AddScoped<IFilesFtpHelper, FilesFtpHelper>();
            services.AddScoped<IEncryptDataGS, EncryptDataGS>();

            services.AddControllers().AddNewtonsoftJson();

            
            // Redis cache
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = _appConfiguration["Redis:Configuration"];
            });
            services.AddDistributedMemoryCache();
            services.AddSingleton<ICacheService, CacheService>();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(_appConfiguration)
                .CreateLogger();

            services.AddLogging(logging =>
            {
                logging.AddSerilog();
            });

            // Cloudinary
            var cloudName = _appConfiguration["Cloudinary:CloudName"];
            var apiKey = _appConfiguration["Cloudinary:ApiKey"];
            var apiSecret = _appConfiguration["Cloudinary:ApiSecret"];

            services.AddSingleton(new Cloudinary(new CloudinaryDotNet.Account(cloudName, apiKey, apiSecret)));

            //services.AddScoped<ICustomReportFile, CustomReportFile>();
            //Configure Abp and Dependency Injection


            string LData = "PExpY2Vuc2U+CjxEYXRhPgo8TGljZW5zZWRUbz5BdmVQb2ludDwvTGljZW5zZWRUbz4KPEVtYWlsVG8+aXRfYmlsbGluZ0BhdmVwb2ludC5jb208L0VtYWlsVG8+CjxMaWNlbnNlVHlwZT5EZXZlbG9wZXIgT0VNPC9MaWNlbnNlVHlwZT4KPExpY2Vuc2VOb3RlPkxpbWl0ZWQgdG8gMSBkZXZlbG9wZXIsIHVubGltaXRlZCBwaHlzaWNhbCBsb2NhdGlvbnM8L0xpY2Vuc2VOb3RlPgo8T3JkZXJJRD4xOTA1MjAwNzE1NDY8L09yZGVySUQ+CjxVc2VySUQ+MTU0ODI2PC9Vc2VySUQ+CjxPRU0+VGhpcyBpcyBhIHJlZGlzdHJpYnV0YWJsZSBsaWNlbnNlPC9PRU0+CjxQcm9kdWN0cz4KPFByb2R1Y3Q+QXNwb3NlLlRvdGFsIGZvciAuTkVUPC9Qcm9kdWN0Pgo8L1Byb2R1Y3RzPgo8RWRpdGlvblR5cGU+RW50ZXJwcmlzZTwvRWRpdGlvblR5cGU+CjxTZXJpYWxOdW1iZXI+Y2JmMzVkNWYtOWE2Ni00ZTI4LTg1ZGQtM2ExN2JiZTM0MTNhPC9TZXJpYWxOdW1iZXI+CjxTdWJzY3JpcHRpb25FeHBpcnk+MjAyMDA2MDQ8L1N1YnNjcmlwdGlvbkV4cGlyeT4KPExpY2Vuc2VWZXJzaW9uPjMuMDwvTGljZW5zZVZlcnNpb24+CjxMaWNlbnNlSW5zdHJ1Y3Rpb25zPmh0dHBzOi8vcHVyY2hhc2UuYXNwb3NlLmNvbS9wb2xpY2llcy91c2UtbGljZW5zZTwvTGljZW5zZUluc3RydWN0aW9ucz4KPC9EYXRhPgo8U2lnbmF0dXJlPnpqZDMrdWgzNTdiZHhqR3JWTTZCN3I2c250TkRBTlRXU2MyQi9RWS9hdmZxTnA0VHk5Z0kxR2V1NUdOaWVwRHArY1JrRFBMdjBDRTZ2MHNjYVZwK1JNTkF5SzdiUzdzeGZSL205Z0NtekFNUlptdUxQTm1laEtZVTNvOGJWVDJvWmRJeEY2dVRTMDhIclJxUnk5SWt6c3BxYmRrcEZFY0lGcHlLbDF2NlF2UT08L1NpZ25hdHVyZT4KPC9MaWNlbnNlPg==";

            Stream stream = new MemoryStream(Convert.FromBase64String(LData));

            stream.Seek(0, SeekOrigin.Begin);
            new Aspose.Cells.License().SetLicense(stream);

            stream.Seek(0, SeekOrigin.Begin);
            new Aspose.Words.License().SetLicense(stream);

            // Hangfire
            if (WebConsts.HangfireDashboardEnabled)
            {
                //Hangfire(Enable to use Hangfire instead of default job manager)
                string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                string hangfirePrefix = _appConfiguration["Hangfire:Prefix"];

                services.AddHangfire(config =>
                {
                    var options = new RedisStorageOptions
                    {
                        Prefix = $"{{{environment}-{hangfirePrefix}}}:"
                    };
                    config.UseRedisStorage(_appConfiguration["Hangfire:Configuration"], options);
                });
            }


            return services.AddAbp<gAMSProWebHostModule>(options =>
            {
                //Configure Log4Net logging
                options.IocManager.IocContainer.AddFacility<LoggingFacility>(
                    f => f.UseAbpLog4Net().WithConfig("log4net.config")
                );

                options.PlugInSources.AddFolder(Path.Combine(_hostingEnvironment.WebRootPath, "Plugins"), SearchOption.AllDirectories);
            });
        }


        private void ConfigureSwagger(IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo() { Title = "AbpZeroTemplate API", Version = "v1" });
                options.DocInclusionPredicate((docName, description) => true);
                options.ParameterFilter<SwaggerEnumParameterFilter>();
                options.SchemaFilter<SwaggerEnumSchemaFilter>();
                options.OperationFilter<SwaggerOperationIdFilter>();
                options.OperationFilter<SwaggerOperationFilter>();
                options.CustomDefaultSchemaIdSelector();

                //add summaries to swagger
                bool canShowSummaries = _appConfiguration.GetValue<bool>("Swagger:ShowSummaries");
                if (canShowSummaries)
                {
                    var hostXmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var hostXmlPath = Path.Combine(AppContext.BaseDirectory, hostXmlFile);
                    options.IncludeXmlComments(hostXmlPath);

                    var applicationXml = $"GSOFTcore.gAMSPro.Core.Application.xml";
                    var applicationXmlPath = Path.Combine(AppContext.BaseDirectory, applicationXml);
                    options.IncludeXmlComments(applicationXmlPath);

                    var webCoreXmlFile = $"GSOFTcore.gAMSPro.Web.Core.xml";
                    var webCoreXmlPath = Path.Combine(AppContext.BaseDirectory, webCoreXmlFile);
                    options.IncludeXmlComments(webCoreXmlPath);
                }
            }).AddSwaggerGenNewtonsoftSupport();
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            //Initializes ABP framework.
            app.UseAbp(options =>
            {
                options.UseAbpRequestLocalization = false; //used below: UseAbpRequestLocalization
            });

            //if (env.IsDevelopment())
            //{
            //    app.UseDeveloperExceptionPage();
            //}
            //else
            //{
            //    app.UseStatusCodePagesWithRedirects("~/Error?statusCode={0}");
            //    app.UseExceptionHandler("/Error");
            //}

            app.UseDeveloperExceptionPage();

            app.UseCors(DefaultCorsPolicyName); //Enable CORS!

            app.UseAuthentication();
            app.UseJwtTokenMiddleware();

            if (bool.Parse(_appConfiguration["IdentityServer:IsEnabled"]))
            {
                app.UseJwtTokenMiddleware("IdentityBearer");
                app.UseIdentityServer();
            }

            // Serilog
            app.UseMiddleware<RequestResponseLoggerMiddleware>();

            app.UseStaticFiles();

            using (var scope = app.ApplicationServices.CreateScope())
            {
                if (scope.ServiceProvider.GetService<DatabaseCheckHelper>().Exist(_appConfiguration["ConnectionStrings:Default"]))
                {
                    app.UseAbpRequestLocalization();
                }
            }

            //app.UseSignalR(routes =>
            //{
            //    routes.MapHub<AbpCommonHub>("/signalr");
            //    routes.MapHub<ChatHub>("/signalr-chat");
            //});

            if (WebConsts.HangfireDashboardEnabled)
            {
                //Hangfire dashboard & server(Enable to use Hangfire instead of default job manager)
                app.UseHangfireDashboard(WebConsts.HangfireDashboardEndPoint, new DashboardOptions
                {
                    Authorization = new[] { new AbpHangfireAuthorizationFilter(AppPermissions.Pages_Administration_HangfireDashboard) }
                    //Authorization = new[] { new MyAuthorizationFilter() }
                });

                app.UseHangfireServer(new BackgroundJobServerOptions() { Queues = new[] { "distribute_process", "send_notification", "expiration_check", "update_state", "auto_process" } });
            }


            if (bool.Parse(_appConfiguration["Payment:Stripe:IsActive"]))
            {
                StripeConfiguration.SetApiKey(_appConfiguration["Payment:Stripe:SecretKey"]);
            }

            if (WebConsts.GraphQL.Enabled)
            {
                app.UseGraphQL<MainSchema>();
                if (WebConsts.GraphQL.PlaygroundEnabled)
                {
                    app.UseGraphQLPlayground(
                        new GraphQLPlaygroundOptions()); //to explorer API navigate https://*DOMAIN*/ui/playground
                }
            }
            app.UseSession();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });

            //app.UseMvc(routes =>
            //{
            //    routes.MapRoute(
            //        name: "defaultWithArea",
            //        template: "{area}/{controller=Home}/{action=Index}/{id?}");

            //    routes.MapRoute(
            //        name: "default",
            //        template: "{controller=Home}/{action=Index}/{id?}");
            //});


            if (WebConsts.SwaggerUiEnabled)
            {
                // Enable middleware to serve generated Swagger as a JSON endpoint
                app.UseSwagger();
                // Enable middleware to serve swagger-ui assets (HTML, JS, CSS etc.)

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(_appConfiguration["App:SwaggerEndPoint"], "gAMSPro API V1");
                    //options.SwaggerEndpoint(_appConfiguration["App:SwaggerEndPoint2"], "gAMSPro API V2");
                    options.IndexStream = () => Assembly.GetExecutingAssembly()
                        .GetManifestResourceStream("GSOFTcore.gAMSPro.Web.wwwroot.swagger.ui.index.html");
                    options.InjectBaseUrl(_appConfiguration["App:ServerRootAddress"]); 
                }); //URL: /swagger


            }

        }
    }
}
