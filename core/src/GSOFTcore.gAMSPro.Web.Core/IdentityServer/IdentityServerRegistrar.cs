using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.EntityFrameworkCore;
using Abp.IdentityServer4vNext;
using IdentityServer4.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace GSOFTcore.gAMSPro.Web.IdentityServer
{
    public static class IdentityServerRegistrar
    {
        public static void Register(IServiceCollection services, IConfigurationRoot configuration, Action<IdentityServerOptions> setupOptions)
        {

            services.AddIdentityServer(setupOptions)
                .AddDeveloperSigningCredential()
                .AddInMemoryIdentityResources(IdentityServerConfig.GetIdentityResources())
                .AddInMemoryApiScopes(IdentityServerConfig.GetApiScopes())
                .AddInMemoryApiResources(IdentityServerConfig.GetApiResources())
                .AddInMemoryClients(IdentityServerConfig.GetClients(configuration))
                .AddAbpPersistedGrants<gAMSProDbContext>()
                .AddAbpIdentityServer<User>();

            //Microsoft.Extensions.DependencyInjection.
            //    AbpZeroIdentityServerBuilderExtensions.
            //    AddAbpIdentityServer<User>(serv);

            //services.AddIdentityServer()
            //    .AddDeveloperSigningCredential()
            //    .AddInMemoryIdentityResources(IdentityServerConfig.GetIdentityResources())
            //    .AddInMemoryApiResources(IdentityServerConfig.GetApiResources())
            //    .AddInMemoryClients(IdentityServerConfig.GetClients(configuration))
            //    .AddAbpPersistedGrants<gAMSProDbContext>()
            //    .AddAbpIdentityServer<User>();
        }
    }
}
