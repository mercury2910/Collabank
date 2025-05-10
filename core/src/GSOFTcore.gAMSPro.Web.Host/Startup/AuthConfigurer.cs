using Abp.AspNetZeroCore.Web.Authentication.External;
using Abp.Authorization;
using Abp.Extensions;
using Abp.Runtime.Security;
using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Web.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Startup
{
    public static class AuthConfigurer
    {
        public static void Configure(IServiceCollection services, IConfiguration configuration)
        {
            var authenticationBuilder = services.AddAuthentication();

            if (bool.Parse(configuration["Authentication:JwtBearer:IsEnabled"]))
            {
				authenticationBuilder.AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        // The signing key must match!
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(configuration["Authentication:JwtBearer:SecurityKey"])),

                        // Validate the JWT Issuer (iss) claim
                        ValidateIssuer = true,
                        ValidIssuer = configuration["Authentication:JwtBearer:Issuer"],

                        // Validate the JWT Audience (aud) claim
                        ValidateAudience = true,
                        ValidAudience = configuration["Authentication:JwtBearer:Audience"],

                        // Validate the token expiry
                        ValidateLifetime = true,

                        // If you want to allow a certain amount of clock drift, set that here
                        ClockSkew = TimeSpan.Zero
                    };

                    options.SecurityTokenValidators.Clear();
                    options.SecurityTokenValidators.Add(new gAMSProJwtSecurityTokenHandler());

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = QueryStringTokenResolver
                    };
                });
            }

			if (bool.Parse(configuration["Authentication:WsFederation:IsEnabled"]))
			{
				authenticationBuilder.AddWsFederation(options =>
				{
					options.MetadataAddress = configuration["Authentication:WsFederation:MetaDataAddress"];
					options.Wtrealm = configuration["Authentication:WsFederation:Wtrealm"];
					options.Events.OnSecurityTokenValidated = context =>
					{
						var jsonClaimMappings = new List<JsonClaimMap>();
						configuration.GetSection("Authentication:WsFederation:ClaimsMapping").Bind(jsonClaimMappings);

						context.AddMappedClaims(jsonClaimMappings);

						return Task.FromResult(0);
					};
				});
			}


			//if (bool.Parse(configuration["Authentication:WsFederation:IsEnabled"]))
			//{
			//	authenticationBuilder.AddWsFederation(options =>
			//	{
			//		options.MetadataAddress = configuration["Authentication:WsFederation:MetaDataAddress"];
			//		options.Wtrealm = configuration["Authentication:WsFederation:Wtrealm"];
			//		options.Events.OnSecurityTokenValidated = context =>
			//		{
			//			var jsonClaimMappings = new List<JsonClaimMap>();
			//			configuration.GetSection("Authentication:WsFederation:ClaimsMapping").Bind(jsonClaimMappings);

			//			context.AddMappedClaims(jsonClaimMappings);

			//			return Task.FromResult(0);
			//		};
			//	});
			//}

			if (bool.Parse(configuration["IdentityServer:IsEnabled"]))
            {
                IdentityModelEventSource.ShowPII = true;
                authenticationBuilder.AddIdentityServerAuthentication("IdentityBearer", options =>
                {
                    options.Authority = configuration["IdentityServer:Authority"];
                    options.ApiName = configuration["IdentityServer:ApiName"];
                    options.ApiSecret = configuration["IdentityServer:ApiSecret"];
                    options.RequireHttpsMetadata = false;
                });
            }
        }

        /* This method is needed to authorize SignalR javascript client.
         * SignalR can not send authorization header. So, we are getting it from query string as an encrypted text. */
        private static Task QueryStringTokenResolver(MessageReceivedContext context)
        {
            if (!context.HttpContext.Request.Path.HasValue)
            {
                return Task.CompletedTask;
            }

            if (context.HttpContext.Request.Path.Value.StartsWith("/signalr"))
            {
                var env = context.HttpContext.RequestServices.GetService<IHostingEnvironment>();
                var config = env.GetAppConfiguration();
                var allowAnonymousSignalRConnection = bool.Parse(config["App:AllowAnonymousSignalRConnection"]);

                return SetToken(context, allowAnonymousSignalRConnection);
            }

            if (context.HttpContext.Request.Path.Value.Contains("/Chat/GetUploadedObject"))
            {
                return SetToken(context, false);
            }

            return Task.CompletedTask;
        }

        private static Task SetToken(MessageReceivedContext context, bool allowAnonymous)
        {
			var qsAuthToken = context.HttpContext.Request.Query["enc_auth_token"].FirstOrDefault();
			var authenticationCookieName = "gAMSPro_IdentityCookie";
			if (qsAuthToken.IsNullOrWhiteSpace() || qsAuthToken == "null")
			{
				qsAuthToken = context.Request.Cookies[authenticationCookieName];
			}

			if (qsAuthToken == null)
			{
				if (!allowAnonymous)
				{
					throw new AbpAuthorizationException("SignalR auth token is missing.");
				}
				return Task.CompletedTask;
			}

			context.Token = SimpleStringCipher.Instance.Decrypt(qsAuthToken, AppConsts.DefaultPassPhrase);

			return Task.CompletedTask;
		}
    }
}
