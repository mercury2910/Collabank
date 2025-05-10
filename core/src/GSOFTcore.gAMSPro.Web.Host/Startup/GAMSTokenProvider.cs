using Abp.Runtime.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Startup
{
	public class AccessToken
	{
		public string token_type { get; set; }
		public string access_token { get; set; }
		public string expires_in { get; set; }
	}
	public class JWTInHeaderMiddleware
	{
		private readonly RequestDelegate _next;

		public JWTInHeaderMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			var authenticationCookieName = "access_token";
			var cookie = context.Request.Cookies[authenticationCookieName];
			if (cookie != null)
			{
				var token = JsonConvert.DeserializeObject<AccessToken>(cookie);
				context.Request.Headers.Append("Authorization", "Bearer " + token.access_token);
			}

			await _next.Invoke(context);
		}
	}

	public class AuthorizationHeader
	{
		private readonly RequestDelegate _next;

		public AuthorizationHeader(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			var headerHost = context.Request.Headers["Host"].FirstOrDefault();
			var headerOrigin = context.Request.Headers["Origin"].FirstOrDefault();

			if (headerOrigin == null)
			{
				headerOrigin = context.Request.Headers["Referer"].FirstOrDefault();
			}

            //if (headerHost != null && headerOrigin != null && (headerHost == headerOrigin || headerOrigin.StartsWith("https://" + headerHost)))
            //{
            //	var authenticationCookieName = "gAMSPro_IdentityCookie";
            //	var token = SimpleStringCipher.Instance.Decrypt(context.Request.Cookies[authenticationCookieName], AppConsts.DefaultPassPhrase);
            //	if (token != null)
            //	{
            //		var headerValue = "Bearer " + token;
            //		if (context.Request.Headers.ContainsKey("Authorization"))
            //		{
            //			context.Request.Headers["Authorization"] = headerValue;
            //		}
            //		else
            //		{
            //			context.Request.Headers.Append("Authorization", headerValue);
            //		}
            //	}
            //	else
            //	{
            //		context.Request.Headers.Remove("Authorization");
            //	}
            //}

            // TODO COOKIE
            //var authenticationCookieName = "gAMSPro_IdentityCookie";
            //var token = SimpleStringCipher.Instance.Decrypt(context.Request.Cookies[authenticationCookieName], AppConsts.DefaultPassPhrase);
            //if (token != null)
            //{
            //    var headerValue = "Bearer " + token;
            //    if (context.Request.Headers.ContainsKey("Authorization"))
            //    {
            //        context.Request.Headers["Authorization"] = headerValue;
            //    }
            //    else
            //    {
            //        context.Request.Headers.Append("Authorization", headerValue);
            //    }
            //}
            //else
            //{
            //    context.Request.Headers.Remove("Authorization");
            //}
            //await _next.Invoke(context);
        }
	}

	public class GAMSTokenProvider : ISecureDataFormat<AuthenticationTicket>
	{
		private readonly string algorithm;
		private readonly TokenValidationParameters validationParameters;

		public GAMSTokenProvider(string algorithm, TokenValidationParameters validationParameters)
		{
			this.algorithm = algorithm;
			this.validationParameters = validationParameters;
		}

		public AuthenticationTicket Unprotect(string protectedText)
		{
			return Unprotect(protectedText, null);
		}

		public AuthenticationTicket Unprotect(string protectedText, string purpose)
		{
			var handler = new JwtSecurityTokenHandler();
			ClaimsPrincipal principal = null;
			SecurityToken validToken = null;

			try
			{
				principal = handler.ValidateToken(protectedText, validationParameters, out validToken);

				var validJwt = validToken as JwtSecurityToken;

				if (validJwt == null)
				{
					throw new ArgumentException("Invalid JWT");
				}

				if (!validJwt.Header.Alg.Equals(algorithm, StringComparison.Ordinal))
				{
					throw new ArgumentException($"Algorithm must be '{algorithm}'");
				}

				// Additional custom validation of JWT claims here (if any)
			}
			catch (SecurityTokenValidationException)
			{
				return null;
			}
			catch (ArgumentException)
			{
				return null;
			}

			// Validation passed. Return a valid AuthenticationTicket:
			return new AuthenticationTicket(principal, new Microsoft.AspNetCore.Authentication.AuthenticationProperties(), "Cookie");
		}

		// This ISecureDataFormat implementation is decode-only
		public string Protect(AuthenticationTicket data)
		{
			throw new NotImplementedException();
		}

		public string Protect(AuthenticationTicket data, string purpose)
		{
			throw new NotImplementedException();
		}
	}
}
