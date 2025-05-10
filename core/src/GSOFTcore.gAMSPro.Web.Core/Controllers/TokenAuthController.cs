using Abp;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.AspNetZeroCore.Web.Authentication.External;
using Abp.Auditing;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Configuration;
using Abp.Configuration.Startup;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.MultiTenancy;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Runtime.Caching;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.UI;
using Abp.Zero.Configuration;
using Common.gAMSPro.Configuration;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Consts;
using GSOFTcore.gAMSPro.Authentication.TwoFactor.Google;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Accounts.Dto;
using GSOFTcore.gAMSPro.Authorization.Impersonation;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Helper;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.Identity;
using GSOFTcore.gAMSPro.MultiTenancy;
using GSOFTcore.gAMSPro.Notifications;
using GSOFTcore.gAMSPro.Sessions;
using GSOFTcore.gAMSPro.Url;
using GSOFTcore.gAMSPro.Web.Authentication.External;
using GSOFTcore.gAMSPro.Web.Authentication.JwtBearer;
using GSOFTcore.gAMSPro.Web.Authentication.TwoFactor;
using GSOFTcore.gAMSPro.Web.Models.TokenAuth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.DirectoryServices.Protocols;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
	[Route("api/[controller]/[action]")]
	public class TokenAuthController : gAMSProControllerBase
	{
		private const string UserIdentifierClaimType = "http://aspnetzero.com/claims/useridentifier";

		private readonly LogInManager _logInManager;
		private readonly ITenantCache _tenantCache;
		private readonly AbpLoginResultTypeHelper _abpLoginResultTypeHelper;
		private readonly TokenAuthConfiguration _configuration;
		private readonly UserManager _userManager;
		private readonly ICacheManager _cacheManager;
		private readonly IOptions<JwtBearerOptions> _jwtOptions;
		private readonly IExternalAuthConfiguration _externalAuthConfiguration;
		private readonly IExternalAuthManager _externalAuthManager;
		private readonly UserRegistrationManager _userRegistrationManager;
		private readonly IImpersonationManager _impersonationManager;
		private readonly IUserLinkManager _userLinkManager;
		private readonly IAppNotifier _appNotifier;
		private readonly ISmsSender _smsSender;
		private readonly IEmailSender _emailSender;
		private readonly IdentityOptions _identityOptions;
		private readonly GoogleAuthenticatorProvider _googleAuthenticatorProvider;
		private readonly ExternalLoginInfoManagerFactory _externalLoginInfoManagerFactory;
		private readonly SignInManager _signInManager;

		private readonly IConfigurationRoot _appConfiguration;
		private readonly IHostingEnvironment _env;
		private readonly IRepository<User, long> _userRepository;

		private readonly IUserAppService _userAppService;

		private readonly IMemoryCache _memoryCache;

		private readonly IRepository<UserRole, long> userRoleRepository;
		private readonly IRepository<Role> roleRepository;
		private readonly ISessionAppService _sessionAppService;
		private readonly IWebUrlService _webUrlService;
		private readonly IMultiTenancyConfig _multiTenancyConfig;
		private readonly UserClaimsPrincipalFactory<User, Role> _userClaimsPrincipalFactory;
		private readonly IDetailLoggerHelper detailLoggerHelper;


		private readonly SignInManager<User> signInAdfs;

		private string angularLoginCallback;
		private readonly string angularLoginCallbackFail;
		private readonly string signoutLink;

		public TokenAuthController(
			LogInManager logInManager,
			ITenantCache tenantCache,
			AbpLoginResultTypeHelper abpLoginResultTypeHelper,
			TokenAuthConfiguration configuration,
			UserManager userManager,
			ICacheManager cacheManager,
			IOptions<JwtBearerOptions> jwtOptions,
			IExternalAuthConfiguration externalAuthConfiguration,
			IExternalAuthManager externalAuthManager,
			UserRegistrationManager userRegistrationManager,
			IImpersonationManager impersonationManager,
			IUserLinkManager userLinkManager,
			IAppNotifier appNotifier,
			ISmsSender smsSender,
			IEmailSender emailSender,
			IOptions<IdentityOptions> identityOptions,
			GoogleAuthenticatorProvider googleAuthenticatorProvider,
			IHostingEnvironment env,
			IRepository<User, long> userRepository,
			SignInManager signInManager,
			IUserAppService userAppService,
			IMemoryCache memoryCache,
			IRepository<UserRole, long> userRoleRepository,
			IRepository<Role> roleRepository,
			IDetailLoggerHelper detailLoggerHelper,
			ExternalLoginInfoManagerFactory externalLoginInfoManagerFactory,


			ISessionAppService sessionAppService,
			IWebUrlService webUrlService,
			IMultiTenancyConfig multiTenancyConfig,
			SignInManager<User> signInAdfs,
			UserClaimsPrincipalFactory<User, Role> userClaimsPrincipalFactory)
		{
			_logInManager = logInManager;
			_tenantCache = tenantCache;
			_abpLoginResultTypeHelper = abpLoginResultTypeHelper;
			_configuration = configuration;
			_userManager = userManager;
			_cacheManager = cacheManager;
			_jwtOptions = jwtOptions;
			_externalAuthConfiguration = externalAuthConfiguration;
			_externalAuthManager = externalAuthManager;
			_userRegistrationManager = userRegistrationManager;
			_impersonationManager = impersonationManager;
			_userLinkManager = userLinkManager;
			_appNotifier = appNotifier;
			_smsSender = smsSender;
			_emailSender = emailSender;
			_googleAuthenticatorProvider = googleAuthenticatorProvider;
			_externalLoginInfoManagerFactory = externalLoginInfoManagerFactory;
			_identityOptions = identityOptions.Value;

			_env = env;
			_appConfiguration = env.GetAppConfiguration();
			_userRepository = userRepository;
			_signInManager = signInManager;
			_userAppService = userAppService;
			_memoryCache = memoryCache;


			_sessionAppService = sessionAppService;
			_webUrlService = webUrlService;
			_multiTenancyConfig = multiTenancyConfig;
			_userClaimsPrincipalFactory = userClaimsPrincipalFactory;


			angularLoginCallback = _appConfiguration["App:ClientRootAddress"] + "/app/admin/dashboard";
			angularLoginCallbackFail = "/account/login-adfs-fail;user-name=";
			signoutLink = _appConfiguration["Authentication:WsFederation:SignOutLink"];
			this.signInAdfs = signInAdfs;
			this.userRoleRepository = userRoleRepository;
			this.roleRepository = roleRepository;
			this.detailLoggerHelper = detailLoggerHelper;
		}

		[HttpGet]
		public async Task<AuthenticateResultModel> AutoLogin()
		{
			var model = new AuthenticateModel()
			{
				UserNameOrEmailAddress = "admin",
				Password = "123qwe"
			};

			var loginResult = await GetLoginResultAsync(
				model.UserNameOrEmailAddress,
				model.Password,
				GetTenancyNameOrNull()
			);

			var returnUrl = model.ReturnUrl;

			if (model.SingleSignIn.HasValue && model.SingleSignIn.Value && loginResult.Result == AbpLoginResultType.Success)
			{
				loginResult.User.SetSignInToken();
				returnUrl = AddSingleSignInParametersToReturnUrl(model.ReturnUrl, loginResult.User.SignInToken, loginResult.User.Id, loginResult.User.TenantId);
			}

			//Password reset
			if (loginResult.User.ShouldChangePasswordOnNextLogin)
			{
				loginResult.User.SetNewPasswordResetCode();
				return new AuthenticateResultModel
				{
					ShouldResetPassword = true,
					PasswordResetCode = loginResult.User.PasswordResetCode,
					UserId = loginResult.User.Id,
					ReturnUrl = returnUrl
				};
			}

			//Two factor auth
			await _userManager.InitializeOptionsAsync(loginResult.Tenant?.Id);
			string twoFactorRememberClientToken = null;
			if (await IsTwoFactorAuthRequiredAsync(loginResult, model))
			{
				if (model.TwoFactorVerificationCode.IsNullOrEmpty())
				{
					//Add a cache item which will be checked in SendTwoFactorAuthCode to prevent sending unwanted two factor code to users.
					_cacheManager
						.GetTwoFactorCodeCache()
						.Set(
							loginResult.User.ToUserIdentifier().ToString(),
							new TwoFactorCodeCacheItem()
						);

					return new AuthenticateResultModel
					{
						RequiresTwoFactorVerification = true,
						UserId = loginResult.User.Id,
						TwoFactorAuthProviders = await _userManager.GetValidTwoFactorProvidersAsync(loginResult.User),
						ReturnUrl = returnUrl
					};
				}

				twoFactorRememberClientToken = await TwoFactorAuthenticateAsync(loginResult.User, model);
			}

			//Login!
			var accessToken = CreateAccessToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));
			var refreshToken = CreateRefreshToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));

			return new AuthenticateResultModel
			{
				AccessToken = accessToken,
				ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds,
				RefreshToken = refreshToken,
				EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
				TwoFactorRememberClientToken = twoFactorRememberClientToken,
				UserId = loginResult.User.Id,
				ReturnUrl = returnUrl
			};
		}

		private byte[] ObjectToByteArray(object obj)
		{
			byte[] bytes;
			using (var _MemoryStream = new MemoryStream())
			{
				IFormatter _BinaryFormatter = new BinaryFormatter();
				_BinaryFormatter.Serialize(_MemoryStream, obj);
				bytes = _MemoryStream.ToArray();
			}
			return bytes;
		}

		// Convert a byte array to an Object
		private object ByteArrayToObject(byte[] arrBytes)
		{
			MemoryStream memStream = new MemoryStream();
			BinaryFormatter binForm = new BinaryFormatter();
			memStream.Write(arrBytes, 0, arrBytes.Length);
			memStream.Seek(0, SeekOrigin.Begin);
			object obj = binForm.Deserialize(memStream);

			return obj;
		}

		private bool LoginAD(string user, string password, string servername = null)
		{

			bool authenticated = false;
			DirectoryEntry entry;

			try
			{
				bool CheckLDAP = SettingManager.GetSettingValue(SettingConsts.UserLoginConsts.LoginMethod) == LoginMethodConsts.Ldap;
				//if (!CheckLDAP)
				//{
				//	return true;
				//}

				//string admin = _appConfiguration["Authentication:LDAP:User"];
				//string passAdmin = _appConfiguration["Authentication:LDAP:Pass"];
				servername = SettingManager.GetSettingValue(SettingConsts.UserLoginConsts.LdapServerName);//Lay thong tin server
																										  //	entry = new DirectoryEntry(servername, admin, passAdmin);//(servername, user, password);//goi LDAP de kiem tra
																										  //object nativeObject = entry.NativeObject;//get thong tin sau kiem tra, neu khong dung se co loi va vao catch -- return false

				// kiểm tra user có tồn tại trong ldap hay không
				//var domain = new PrincipalContext(ContextType.Domain, servername.Replace("LDAP://", ""), admin, passAdmin);
				//var isValidUser = UserPrincipal.FindByIdentity(domain, user);


				//if (isValidUser == null)
				//{
				//	existLDAP = false;
				//	return false;
				//}
				var entry2 = new DirectoryEntry(servername, user, password);

				try
				{

					object nativeObject2 = entry2.NativeObject;

				}
				catch (DirectoryServicesCOMException lexc)
				{
					throw new ValidationException(lexc.Message);
					string error = lexc.ExtendedErrorMessage;
					string pp = error.Substring(76, 4);
					string ppp = pp.Trim();

					if ("531" == ppp || "773" == ppp)
					{
						_memoryCache.Set("ENTRY" + user, entry2, DateTimeOffset.Now.Add(TimeSpan.FromDays(1)));

						return true;
					}
					else
					{
						return false;
					}
				}
				//userOk = true;

				authenticated = true;//login thanh cong
				_memoryCache.Set("ENTRY" + user, entry2, DateTimeOffset.Now.Add(TimeSpan.FromDays(1)));
			}

			catch (Exception ex)
			{
				throw new ValidationException(ex.Message);
				return false;
			}
			//Xu ly session sau khi dang nhap thanh cong, luu lai entry de xu l? lay thong tin khi tao moi user neu can

			return authenticated;
		}

		private bool LoginFederation(AuthenticateModel model)
		{
			return true;
		}

		[HttpPost]
		public async Task<AuthenticateResultModel> AuthenticateLdap([FromBody] AuthenticateModel model)
		{
			var loginLdapResult = LoginAD(model.UserNameOrEmailAddress, model.Password);
			if (!loginLdapResult)
			{
				model.Password = "-";
				return await Authenticate(model, true);
			}
			return await Authenticate(model, false);
		}




		[HttpPost]
		public async Task<AuthenticateResultModel> AuthenticateOpenid([FromBody] AuthenticateModel model)
		{
			var loginOpenidResult = LoginAD(model.UserNameOrEmailAddress, model.Password);
			if (!loginOpenidResult)
			{
				model.Password = "-";
				return await Authenticate(model, true);
			}
			return await Authenticate(model, false);
		}

		[HttpPost]
		public async Task<AuthenticateResultModel> AuthenticateFederation([FromBody] AuthenticateModel model)
		{
			var loginResult = LoginFederation(model);

			if (!loginResult)
			{
				model.Password = "-";
				return await Authenticate(model, true);
			}
			return await Authenticate(model, false);
		}

		[HttpPost]
		public async Task<TL_USER_SearchResult> GetUserADFSInfomation(string user)
		{
			string serverName = _appConfiguration["Authentication:WsFederation:GetUserInfo:LdapServer"];
			string userName = _appConfiguration["Authentication:WsFederation:GetUserInfo:UserName"];
			string password = _appConfiguration["Authentication:WsFederation:GetUserInfo:Password"];

			var entry = _memoryCache.Get("ENTRY" + userName);

			if (entry == null)
			{
				LoginAD(userName, password, serverName);
			}

			return await GetUserInfomation(user, userName);
		}

		[HttpPost]
		public async Task<TL_USER_SearchResult> GetUserInfomation(string user, string currentUserName = null)
		{
			try
			{
				//string servername = System.Web.Configuration.WebConfigurationManager.AppSettings["serverName"].ToString();
				//string servernameUser = System.Web.Configuration.WebConfigurationManager.AppSettings["servernameUser"].ToString();
				//string UserAD = System.Web.Configuration.WebConfigurationManager.AppSettings["UserAD"].ToString();
				//string PasswordAD = System.Web.Configuration.WebConfigurationManager.AppSettings["PasswordAD"].ToString();

				bool checkLDAP = SettingManager.GetSettingValue(SettingConsts.UserLoginConsts.LoginMethod) == LoginMethodConsts.Ldap || SettingManager.GetSettingValue(SettingConsts.UserLoginConsts.LoginMethod) == LoginMethodConsts.Adfs;

				if (!checkLDAP)
				{
					return new TL_USER_SearchResult() { TLNANME = user, TLFullName = "", RESULT = LdapResultStatusConsts.Failed };
				}

				var u = await _userManager.FindByNameAsync(user);

				if (u != null)
				{
					return new TL_USER_SearchResult() { TLNANME = user, TLFullName = "", RESULT = LdapResultStatusConsts.AlreadyHas };
				}

				//DirectoryEntry entry = new DirectoryEntry(servername, UserAD, PasswordAD);

				if (currentUserName == null)
				{
					var currentUser = await _userManager.FindByIdAsync(AbpSession.GetUserId().ToString());
					currentUserName = currentUser.UserName;
				}

				DirectoryEntry entry = _memoryCache.Get("ENTRY" + currentUserName) as DirectoryEntry;
				DirectorySearcher ds = new DirectorySearcher(entry)
				{
					Filter = "(samaccountname=" + user + ")"
				};

				ds.PropertiesToLoad.Add("mail");
				ds.PropertiesToLoad.Add("displayname");
				ds.PropertiesToLoad.Add("givenName");
				ds.PropertiesToLoad.Add("sn");
				ds.PropertiesToLoad.Add("telephonenumber");
				SearchResult results = ds.FindOne();
				//DirectoryEntry ac = (DirectoryEntry)results.GetDirectoryEntry();                    
				//PrincipalContext ctx = new PrincipalContext(ContextType.Domain, servernameUser, UserAD, PasswordAD);
				//UserPrincipal userInfo = UserPrincipal.FindByIdentity(ctx, user);
				//DirectoryEntry deUser = userInfo.GetUnderlyingObject() as DirectoryEntry;
				//DirectoryEntry deUserContainer = deUser.Parent;
				//var a = deUserContainer.Properties["distinguishedName"].Value;

				string lstName = results.Properties["givenName"].Count > 0 ? results.Properties["givenName"][0].ToString() : "";
				string firstName = results.Properties["sn"].Count > 0 ? results.Properties["sn"][0].ToString() : "";

				TL_USER_SearchResult dataReturn = new TL_USER_SearchResult()
				{
					RESULT = LdapResultStatusConsts.Success,
					//TLNANME = user,
					// APPROVE_DT = results.Properties["whencreated"].Count > 0 ? Convert.ToDateTime(results.Properties["whencreated"][0].ToString()) : DateTime.Now,
					TLFullName = (firstName + " " + lstName).Trim(),
					EMAIL = results.Properties["mail"].Count > 0 ? results.Properties["mail"][0].ToString() : "",
					//EMAIL = userInfo.EmailAddress,
					PHONE = results.Properties["telephonenumber"].Count > 0 ? results.Properties["telephonenumber"][0].ToString() : "",
					//   ADDRESS = (results.Properties["streetaddress"].Count > 0 ? (results.Properties["streetaddress"][0].ToString() + ", ") : "") +
					//  (results.Properties["l"].Count > 0 ? (results.Properties["l"][0].ToString() + ", ") : "") +
					//  (results.Properties["co"].Count > 0 ? results.Properties["co"][0].ToString() : "")

				};
				return dataReturn;
			}
			catch (Exception)
			{
				return null;
			}
		}

		[HttpPost]
		public async Task<AuthenticateResultModel> Authenticate([FromBody] AuthenticateModel model)
		{
			var requiredPassword = _appConfiguration.GetValue<bool>("IdentityServer:RequiredPassword");
			return await Authenticate(model, requiredPassword);
		}

		private async Task<AuthenticateResultModel> Authenticate(AuthenticateModel model, bool requiredPassword)
		{
			//var user = _userRepository.GetAll().IgnoreQueryFilters().Where(x => x.UserName == model.UserNameOrEmailAddress && x.IsDeleted == false).FirstOrDefault();
			var user = await _userManager.FindByNameAsync(model.UserNameOrEmailAddress);

			if (user == null)
			{
				throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(AbpLoginResultType.InvalidUserNameOrEmailAddress, model.UserNameOrEmailAddress, null);
			}

			if (user.AuthStatus != ApproveStatusConsts.Approve)
			{
				throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(AbpLoginResultType.LockedOut, model.UserNameOrEmailAddress, null);
			}

			if (user.SubbrId == null)
			{
				throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(AbpLoginResultType.LockedOut, model.UserNameOrEmailAddress, null);
			}

			if (!requiredPassword)
			{
				var identity1 = new ClaimsIdentity("Identity.Application");

				identity1.AddClaim(new Claim(AbpClaimTypes.UserId, user.Id.ToString()));
				identity1.AddClaim(new Claim(AbpClaimTypes.UserName, user.UserName.ToString()));
				identity1.AddClaim(new Claim("AspNet.Identity.SecurityStamp", user.SecurityStamp));
				identity1.AddClaim(new Claim(AbpClaimTypes.TenantId, "1"));

				var userRoleQuery = userRoleRepository.GetAll().IgnoreQueryFilters();
				var roleQuery = roleRepository.GetAll().IgnoreQueryFilters();
				var roles = (from userRole in userRoleQuery
							 join role in roleQuery on userRole.RoleId equals role.Id
							 where userRole.UserId == user.Id
							 select role.Name).ToList();

				foreach (var role in roles)
				{
					identity1.AddClaim(new Claim(AbpClaimTypes.Role, role));
				}

				var jwtToken = CreateAccessToken(await CreateJwtClaims(identity1, user));


				var result = new AuthenticateResultModel()
				{
					AccessToken = jwtToken,
					IsLoginNoPassword = true,
					ImpersonateOutput = new ImpersonateOutput
					{
						ImpersonationToken = await _impersonationManager.GetImpersonationToken(user, AbpSession.TenantId, jwtToken),
						TenancyName = GetTenancyNameOrNull(),
						TenancyId = AbpSession.TenantId,
						UserId = user.Id
					}
				};

				return result; ;
			}


			var loginResult = await GetLoginResultAsync(
				model.UserNameOrEmailAddress,
				model.Password,
				GetTenancyNameOrNull()
			);

			var returnUrl = model.ReturnUrl;

			if (model.SingleSignIn.HasValue && model.SingleSignIn.Value && loginResult.Result == AbpLoginResultType.Success)
			{
				loginResult.User.SetSignInToken();
				returnUrl = AddSingleSignInParametersToReturnUrl(model.ReturnUrl, loginResult.User.SignInToken, loginResult.User.Id, loginResult.User.TenantId);
			}


			//Password reset
			if (loginResult.User.ShouldChangePasswordOnNextLogin)
			{
				loginResult.User.SetNewPasswordResetCode();
				return new AuthenticateResultModel
				{
					ShouldResetPassword = true,
					PasswordResetCode = loginResult.User.PasswordResetCode,
					UserId = loginResult.User.Id,
					ReturnUrl = returnUrl
				};
			}

			//Two factor auth
			await _userManager.InitializeOptionsAsync(loginResult.Tenant?.Id);
			string twoFactorRememberClientToken = null;
			if (await IsTwoFactorAuthRequiredAsync(loginResult, model))
			{
				if (model.TwoFactorVerificationCode.IsNullOrEmpty())
				{
					//Add a cache item which will be checked in SendTwoFactorAuthCode to prevent sending unwanted two factor code to users.
					_cacheManager
						.GetTwoFactorCodeCache()
						.Set(
							loginResult.User.ToUserIdentifier().ToString(),
							new TwoFactorCodeCacheItem()
						);

					return new AuthenticateResultModel
					{
						RequiresTwoFactorVerification = true,
						UserId = loginResult.User.Id,
						TwoFactorAuthProviders = await _userManager.GetValidTwoFactorProvidersAsync(loginResult.User),
						ReturnUrl = returnUrl
					};
				}

				twoFactorRememberClientToken = await TwoFactorAuthenticateAsync(loginResult.User, model);
			}

			//Login!
			var accessToken = CreateAccessToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));
			var refreshToken = CreateRefreshToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));

			return new AuthenticateResultModel
			{
				AccessToken = accessToken,
				ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds,
				RefreshToken = refreshToken,
				EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
				TwoFactorRememberClientToken = twoFactorRememberClientToken,
				UserId = loginResult.User.Id,
				ReturnUrl = returnUrl
			};
		}

		[HttpPost]
		public async Task<RefreshTokenResult> RefreshToken(string refreshToken)
		{
			if (string.IsNullOrWhiteSpace(refreshToken))
			{
				throw new ArgumentNullException(nameof(refreshToken));
			}

			if (!IsRefreshTokenValid(refreshToken, out var principal))
			{
				throw new ValidationException("Refresh token is not valid!");
			}

			var accessToken = CreateAccessToken(principal.Claims);

			return await Task.FromResult(new RefreshTokenResult(accessToken));
		}

		private bool IsRefreshTokenValid(string refreshToken, out ClaimsPrincipal principal)
		{
			principal = null;

			try
			{
				var validationParameters = new TokenValidationParameters
				{
					ValidAudience = _configuration.Audience,
					ValidIssuer = _configuration.Issuer,
					IssuerSigningKey = _configuration.SecurityKey
				};

				foreach (var validator in _jwtOptions.Value.SecurityTokenValidators)
				{
					if (validator.CanReadToken(refreshToken))
					{
						try
						{
							principal = validator.ValidateToken(refreshToken, validationParameters, out _);
							return true;
						}
						catch (Exception ex)
						{
							Logger.Debug(ex.ToString(), ex);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Debug(ex.ToString(), ex);
			}

			return false;
		}

		[HttpGet]
		public async Task LogOut()
		{
			if (AbpSession.UserId != null)
			{
				var tokenValidityKeyInClaims = User.Claims.First(c => c.Type == AppConsts.TokenValidityKey);
				await _userManager.RemoveTokenValidityKeyAsync(_userManager.GetUser(AbpSession.ToUserIdentifier()), tokenValidityKeyInClaims.Value);
				_cacheManager.GetCache(AppConsts.TokenValidityKey).Remove(tokenValidityKeyInClaims.Value);

				var authenticationCookieName = "gAMSPro_IdentityCookie";
				if (Request.Cookies[authenticationCookieName] != null)
				{
					Response.Cookies.Append(authenticationCookieName, " ", new CookieOptions()
					{
						Expires = DateTime.Today.AddDays(-1)
					});
				}
			}
		}

		[HttpPost]
		public async Task SendTwoFactorAuthCode([FromBody] SendTwoFactorAuthCodeModel model)
		{
			var cacheKey = new UserIdentifier(AbpSession.TenantId, model.UserId).ToString();

			var cacheItem = await _cacheManager
				.GetTwoFactorCodeCache()
				.GetOrDefaultAsync(cacheKey);

			if (cacheItem == null)
			{
				//There should be a cache item added in Authenticate method! This check is needed to prevent sending unwanted two factor code to users.
				throw new UserFriendlyException(L("SendSecurityCodeErrorMessage"));
			}

			var user = await _userManager.FindByIdAsync(model.UserId.ToString());

			if (model.Provider != GoogleAuthenticatorProvider.Name)
			{
				cacheItem.Code = await _userManager.GenerateTwoFactorTokenAsync(user, model.Provider);
				var message = L("EmailSecurityCodeBody", cacheItem.Code);

				if (model.Provider == "Email")
				{
					await _emailSender.SendAsync(await _userManager.GetEmailAsync(user), L("EmailSecurityCodeSubject"),
						message);
				}
				else if (model.Provider == "Phone")
				{
					await _smsSender.SendAsync(await _userManager.GetPhoneNumberAsync(user), message);
				}
			}

			_cacheManager.GetTwoFactorCodeCache().Set(
					cacheKey,
					cacheItem
				);
			_cacheManager.GetCache("ProviderCache").Set(
				"Provider",
				model.Provider
			);
		}

		[HttpPost]
		public async Task<ImpersonatedAuthenticateResultModel> ImpersonatedAuthenticate(string impersonationToken)
		{

			var result = await _impersonationManager.GetImpersonatedUserAndIdentity(impersonationToken);

			string accessToken = null;
			accessToken = result.JwtToken;

			if (accessToken == null)
			{
				accessToken = CreateAccessToken(await CreateJwtClaims(result.Identity, result.User));
			}

			return new ImpersonatedAuthenticateResultModel
			{
				AccessToken = accessToken,
				EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
				ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds
			};
		}

		[HttpPost]
		public async Task<SwitchedAccountAuthenticateResultModel> LinkedAccountAuthenticate(string switchAccountToken)
		{
			var result = await _userLinkManager.GetSwitchedUserAndIdentity(switchAccountToken);
			var accessToken = CreateAccessToken(await CreateJwtClaims(result.Identity, result.User));

			return new SwitchedAccountAuthenticateResultModel
			{
				AccessToken = accessToken,
				EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
				ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds
			};
		}

		[HttpGet]
		public List<ExternalLoginProviderInfoModel> GetExternalAuthenticationProviders()
		{
			return ObjectMapper.Map<List<ExternalLoginProviderInfoModel>>(_externalAuthConfiguration.Providers);
		}

		[HttpPost]
		public async Task<ExternalAuthenticateResultModel> ExternalAuthenticate([FromBody] ExternalAuthenticateModel model)
		{
			var externalUser = await GetExternalUserInfo(model);

			var loginResult = await _logInManager.LoginAsync(new UserLoginInfo(model.AuthProvider, model.ProviderKey, model.AuthProvider), GetTenancyNameOrNull());

			switch (loginResult.Result)
			{
				case AbpLoginResultType.Success:
					{
						var accessToken = CreateAccessToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));

						var returnUrl = model.ReturnUrl;

						if (model.SingleSignIn.HasValue && model.SingleSignIn.Value && loginResult.Result == AbpLoginResultType.Success)
						{
							loginResult.User.SetSignInToken();
							returnUrl = AddSingleSignInParametersToReturnUrl(model.ReturnUrl, loginResult.User.SignInToken, loginResult.User.Id, loginResult.User.TenantId);
						}

						return new ExternalAuthenticateResultModel
						{
							AccessToken = accessToken,
							EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
							ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds,
							ReturnUrl = returnUrl
						};
					}
				case AbpLoginResultType.UnknownExternalLogin:
					{
						var newUser = await RegisterExternalUserAsync(externalUser);
						if (!newUser.IsActive)
						{
							return new ExternalAuthenticateResultModel
							{
								WaitingForActivation = true
							};
						}

						//Try to login again with newly registered user!
						loginResult = await _logInManager.LoginAsync(new UserLoginInfo(model.AuthProvider, model.ProviderKey, model.AuthProvider), GetTenancyNameOrNull());
						if (loginResult.Result != AbpLoginResultType.Success)
						{
							throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(
								loginResult.Result,
								model.ProviderKey,
								GetTenancyNameOrNull()
							);
						}

						var accessToken = CreateAccessToken(await CreateJwtClaims(loginResult.Identity, loginResult.User));


						return new ExternalAuthenticateResultModel
						{
							AccessToken = accessToken,
							EncryptedAccessToken = GetEncryptedAccessToken(accessToken),
							ExpireInSeconds = (int)_configuration.Expiration.TotalSeconds
						};
					}
				default:
					{
						throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(
							loginResult.Result,
							model.ProviderKey,
							GetTenancyNameOrNull()
						);
					}
			}
		}

		#region Etc

		[AbpMvcAuthorize]
		[HttpGet]
		public async Task<ActionResult> TestNotification(string message = "", string severity = "info")
		{
			if (message.IsNullOrEmpty())
			{
				message = "This is a test notification, created at " + Clock.Now;
			}

			await _appNotifier.SendMessageAsync(
				AbpSession.ToUserIdentifier(),
				message,
				severity.ToPascalCase().ToEnum<NotificationSeverity>()
				);

			return Content("Sent notification: " + message);
		}

		#endregion

		private async Task<User> RegisterExternalUserAsync(ExternalAuthUserInfo externalLoginInfo)
		{
			string username;

			using (var providerManager = _externalLoginInfoManagerFactory.GetExternalLoginInfoManager(externalLoginInfo.Provider))
			{
				username = providerManager.Object.GetUserNameFromExternalAuthUserInfo(externalLoginInfo);
			}

			var user = await _userRegistrationManager.RegisterAsync(
				externalLoginInfo.Name,
				externalLoginInfo.Surname,
				externalLoginInfo.EmailAddress,
				username,
				Authorization.Users.User.CreateRandomPassword(),
				true,
				null
			);

			user.Logins = new List<UserLogin>
			{
				new UserLogin
				{
					LoginProvider = externalLoginInfo.Provider,
					ProviderKey = externalLoginInfo.ProviderKey,
					TenantId = user.TenantId
				}
			};

			await CurrentUnitOfWork.SaveChangesAsync();

			return user;
		}

		private async Task<ExternalAuthUserInfo> GetExternalUserInfo(ExternalAuthenticateModel model)
		{
			var userInfo = await _externalAuthManager.GetUserInfo(model.AuthProvider, model.ProviderAccessCode);
			if (userInfo.ProviderKey != model.ProviderKey)
			{
				throw new UserFriendlyException(L("CouldNotValidateExternalUser"));
			}

			return userInfo;
		}

		private async Task<bool> IsTwoFactorAuthRequiredAsync(AbpLoginResult<Tenant, User> loginResult, AuthenticateModel authenticateModel)
		{
			if (!await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEnabled))
			{
				return false;
			}

			if (!loginResult.User.IsTwoFactorEnabled)
			{
				return false;
			}

			if ((await _userManager.GetValidTwoFactorProvidersAsync(loginResult.User)).Count <= 0)
			{
				return false;
			}

			if (await TwoFactorClientRememberedAsync(loginResult.User.ToUserIdentifier(), authenticateModel))
			{
				return false;
			}

			return true;
		}

		private async Task<bool> TwoFactorClientRememberedAsync(UserIdentifier userIdentifier, AuthenticateModel authenticateModel)
		{
			if (!await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsRememberBrowserEnabled))
			{
				return false;
			}

			if (string.IsNullOrWhiteSpace(authenticateModel.TwoFactorRememberClientToken))
			{
				return false;
			}

			try
			{
				var validationParameters = new TokenValidationParameters
				{
					ValidAudience = _configuration.Audience,
					ValidIssuer = _configuration.Issuer,
					IssuerSigningKey = _configuration.SecurityKey
				};

				foreach (var validator in _jwtOptions.Value.SecurityTokenValidators)
				{
					if (validator.CanReadToken(authenticateModel.TwoFactorRememberClientToken))
					{
						try
						{
							var principal = validator.ValidateToken(authenticateModel.TwoFactorRememberClientToken, validationParameters, out _);
							var useridentifierClaim = principal.FindFirst(c => c.Type == UserIdentifierClaimType);
							if (useridentifierClaim == null)
							{
								return false;
							}

							return useridentifierClaim.Value == userIdentifier.ToString();
						}
						catch (Exception ex)
						{
							Logger.Debug(ex.ToString(), ex);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Debug(ex.ToString(), ex);
			}

			return false;
		}

		/* Checkes two factor code and returns a token to remember the client (browser) if needed */
		private async Task<string> TwoFactorAuthenticateAsync(User user, AuthenticateModel authenticateModel)
		{
			var twoFactorCodeCache = _cacheManager.GetTwoFactorCodeCache();
			var userIdentifier = user.ToUserIdentifier().ToString();
			var cachedCode = await twoFactorCodeCache.GetOrDefaultAsync(userIdentifier);
			var provider = _cacheManager.GetCache("ProviderCache").Get("Provider", cache => cache).ToString();

			if (provider == GoogleAuthenticatorProvider.Name)
			{
				if (!await _googleAuthenticatorProvider.ValidateAsync("TwoFactor", authenticateModel.TwoFactorVerificationCode, _userManager, user))
				{
					throw new UserFriendlyException(L("InvalidSecurityCode"));
				}
			}
			else if (cachedCode?.Code == null || cachedCode.Code != authenticateModel.TwoFactorVerificationCode)
			{
				throw new UserFriendlyException(L("InvalidSecurityCode"));
			}

			//Delete from the cache since it was a single usage code
			await twoFactorCodeCache.RemoveAsync(userIdentifier);

			if (authenticateModel.RememberClient)
			{
				if (await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsRememberBrowserEnabled))
				{
					return CreateAccessToken(new[]
						{
							new Claim(UserIdentifierClaimType, user.ToUserIdentifier().ToString())
						},
						TimeSpan.FromDays(365)
					);
				}
			}

			return null;
		}



		private async Task<AbpLoginResult<Tenant, User>> GetLoginResultAsync(string usernameOrEmailAddress, string password, string tenancyName)
		{

			AbpLoginResult<Tenant, User> loginResult = await _logInManager.LoginAsync(usernameOrEmailAddress, password, tenancyName);

			switch (loginResult.Result)
			{
				case AbpLoginResultType.Success:
					return loginResult;
				default:
					throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(loginResult.Result, usernameOrEmailAddress, tenancyName);
			}
		}

		private string CreateAccessToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
		{
			var token = CreateToken(claims, expiration ?? _configuration.Expiration);

			var headerHost = HttpContext.Request.Headers["Host"].FirstOrDefault();
			var headerOrigin = HttpContext.Request.Headers["Origin"].FirstOrDefault();

			if (headerOrigin == null)
			{
				headerOrigin = HttpContext.Request.Headers["Referer"].FirstOrDefault();
			}

            //if(headerHost!=null && headerOrigin !=null && (headerHost == headerOrigin || "https://" + headerHost == headerOrigin))
            //{
            //	CookieOptions option = new CookieOptions
            //	{
            //		Expires = DateTime.Now.AddMilliseconds(100353500),
            //		HttpOnly = true,
            //		Secure = true,
            //		IsEssential = true
            //	};
            //	token = SimpleStringCipher.Instance.Encrypt(token, AppConsts.DefaultPassPhrase);
            //	Response.Cookies.Append("gAMSPro_IdentityCookie", token, option);
            //	token = " ";
            //}


            // TODO COOKIE
            //CookieOptions option = new CookieOptions
            //{
            //    Expires = DateTime.Now.AddMilliseconds(100353500),
            //    HttpOnly = true,
            //    Secure = true,
            //    IsEssential = true
            //};
            //token = SimpleStringCipher.Instance.Encrypt(token, AppConsts.DefaultPassPhrase);
            //Response.Cookies.Append("gAMSPro_IdentityCookie", token, option);
            //token = " ";

            return token;
        }

		private string CreateRefreshToken(IEnumerable<Claim> claims)
		{
			return CreateToken(claims, AppConsts.RefreshTokenExpiration);
		}

		private string CreateToken(IEnumerable<Claim> claims, TimeSpan? expiration = null)
		{
			var now = DateTime.UtcNow;

			var jwtSecurityToken = new JwtSecurityToken(
				issuer: _configuration.Issuer,
				audience: _configuration.Audience,
				claims: claims,
				notBefore: now,
				signingCredentials: _configuration.SigningCredentials,
				expires: expiration == null ?
					(DateTime?)null :
					now.Add(expiration.Value)
			);

			return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
		}

		private static string GetEncryptedAccessToken(string accessToken)
		{
			if (accessToken == " ")
			{
				return " ";
			}
			return SimpleStringCipher.Instance.Encrypt(accessToken, AppConsts.DefaultPassPhrase);
		}

		private async Task<IEnumerable<Claim>> CreateJwtClaims(ClaimsIdentity identity, User user, TimeSpan? expiration = null)
		{
			var tokenValidityKey = Guid.NewGuid().ToString();
			var claims = identity.Claims.ToList();
			//var nameIdClaim = claims.First(c => c.Type == _identityOptions.ClaimsIdentity.UserIdClaimType);

			//if (_identityOptions.ClaimsIdentity.UserIdClaimType != JwtRegisteredClaimNames.Sub)
			//{
			//    claims.Add(new Claim(JwtRegisteredClaimNames.Sub, nameIdClaim.Value));
			//}

			var userIdentifier = new UserIdentifier(AbpSession.TenantId, user.Id);

			claims.AddRange(new[]
			{
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.Now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
				new Claim(AppConsts.TokenValidityKey, tokenValidityKey),
				new Claim(AppConsts.USER_TLSUBBRID, user.SubbrId),
				new Claim(AppConsts.UserIdentifier, userIdentifier.ToUserIdentifierString())
			});

			_cacheManager
				.GetCache(AppConsts.TokenValidityKey)
				.Set(tokenValidityKey, "");

			await _userManager.AddTokenValidityKeyAsync(user, tokenValidityKey,
				DateTime.UtcNow.Add(expiration ?? _configuration.Expiration));



			return claims;
		}

		#region ADFS

		private string AddSingleSignInParametersToReturnUrl(string returnUrl, string signInToken, long userId, int? tenantId)
		{
			returnUrl += (returnUrl.Contains("?") ? "&" : "?") +
						 "accessToken=" + signInToken +
						 "&userId=" + Convert.ToBase64String(Encoding.UTF8.GetBytes(userId.ToString()));
			if (tenantId.HasValue)
			{
				returnUrl += "&tenantId=" + Convert.ToBase64String(Encoding.UTF8.GetBytes(tenantId.Value.ToString()));
			}

			return returnUrl;
		}


		private string GetAppHomeUrl()
		{
			return Url.Action("Index", "Home", new { area = "App" });
		}


		private string NormalizeReturnUrl(string returnUrl, Func<string> defaultValueBuilder = null)
		{
			if (defaultValueBuilder == null)
			{
				defaultValueBuilder = GetAppHomeUrl;
			}

			if (returnUrl.IsNullOrEmpty())
			{
				return defaultValueBuilder();
			}

			if (Url.IsLocalUrl(returnUrl) || _webUrlService.GetRedirectAllowedExternalWebSites().Any(returnUrl.Contains))
			{
				return returnUrl;
			}

			return defaultValueBuilder();
		}

		[HttpPost]
		public ActionResult ExternalLogin(string provider, string returnUrl, string ss = "")
		{
			var redirectUrl = Url.Action(
				"ExternalLoginCallback",
				"TokenAuth",
				new
				{
					ReturnUrl = returnUrl,
					authSchema = provider,
					ss = ss
				});

			var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);


			return Challenge(properties, provider);
		}

		private string GetTenancyNameOrNull()
		{
			if (!AbpSession.TenantId.HasValue)
			{
				return null;
			}

			return _tenantCache.GetOrNull(AbpSession.TenantId.Value)?.TenancyName;
		}

		[HttpGet]
		public async Task<ActionResult> LoginAdfs(string returnUrl = "", string ss = "")
		{
			var key = detailLoggerHelper.StartLog("api/TokenAuth/LoginAdfs");
			if (returnUrl.IsNullOrWhiteSpace())
			{
				returnUrl = "/api/TokenAuth/ExternalLoginCallback";
			}

			returnUrl = NormalizeReturnUrl(returnUrl);

			if (!string.IsNullOrEmpty(ss) && ss.Equals("true", StringComparison.OrdinalIgnoreCase) && AbpSession.UserId > 0)
			{
				var updateUserSignInTokenOutput = await _sessionAppService.UpdateUserSignInToken();
				returnUrl = AddSingleSignInParametersToReturnUrl(returnUrl, updateUserSignInTokenOutput.SignInToken, AbpSession.UserId.Value, AbpSession.TenantId);
				return Redirect(returnUrl);
			}

			ViewBag.ReturnUrl = returnUrl;
			ViewBag.IsMultiTenancyEnabled = _multiTenancyConfig.IsEnabled;
			ViewBag.SingleSignIn = ss;

			detailLoggerHelper.EndLog(key);

			return ExternalLogin("WsFederation", returnUrl, string.Empty);
		}
		//[HttpGet]
		//public async Task<ActionResult> LoginAzureAD(string returnUrl = "", string ss = "")
		//{

			
		//	//var scope = _configuration["CallApi:ScopeForAccessToken"];
		//	var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(new[] { scope });

		
			
		//	return ExternalLogin("WsFederation", returnUrl, string.Empty);
		//}

		[HttpGet]
		[UnitOfWork]
		public virtual async Task<ActionResult> ExternalLoginCallback(string returnUrl, string remoteError = null, string ss = "")
		{
			var key = detailLoggerHelper.StartLog("api/TokenAuth/ExternalLoginCallback");
			returnUrl = NormalizeReturnUrl(returnUrl);

			if (remoteError != null)
			{
				Logger.Error("Remote Error in ExternalLoginCallback: " + remoteError);
				throw new UserFriendlyException(L("CouldNotCompleteLoginOperation"));
			}

			var externalLoginInfo = await _signInManager.GetExternalLoginInfoAsync();
			if (externalLoginInfo == null)
			{
				Logger.Warn("Could not get information from external login.");
				return RedirectToAction(nameof(LoginAdfs));
			}

			var tenancyName = GetTenancyNameOrNull();


			var info = await signInAdfs.GetExternalLoginInfoAsync();

			var result = await signInAdfs.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

			detailLoggerHelper.ActionLog(key, "ExternalLoginSignInAsync");

			var userName = info.ProviderKey;

			if (userName != null)
			{
				//var userRoles = (await _userManager.GetRolesAsync(loginResult.User)).ToList();
				//var principal = await _userClaimsPrincipalFactory.CreateAsync(loginResult.User);
				////await _signInManager.SignInAsync(loginResult.Identity, false);
				//await _signInManager.SignInAsync(principal.Identity as ClaimsIdentity, false);
				//if (!string.IsNullOrEmpty(ss) && ss.Equals("true", StringComparison.OrdinalIgnoreCase) && loginResult.Result == AbpLoginResultType.Success)
				//{
				//    loginResult.User.SetSignInToken();
				//    returnUrl = AddSingleSignInParametersToReturnUrl(returnUrl, loginResult.User.SignInToken, loginResult.User.Id, loginResult.User.TenantId);
				//}

				try
				{
					AuthenticateModel model = new AuthenticateModel()
					{
						UserNameOrEmailAddress = userName,
						RememberClient = true,
						Password = "1"
					};

					var authenticateModel = await Authenticate(model, false);

					//angularLoginCallback += "/?impersonationToken=" + authenticateModel.ImpersonateOutput.ImpersonationToken;

					detailLoggerHelper.ActionLog(key, "Authenticate");

					detailLoggerHelper.EndLog(key);

					return Redirect(angularLoginCallback);
				}
				catch
				{
					angularLoginCallback = angularLoginCallbackFail + userName;
					detailLoggerHelper.EndLog(key);
					return Redirect(angularLoginCallback);
				}
			}

			angularLoginCallback += ";status=fail";
			detailLoggerHelper.EndLog(key);
			return Redirect(angularLoginCallback);

			//var loginResult = await _logInManager.LoginAsync(externalLoginInfo, tenancyName);

			//switch (loginResult.Result)
			//{
			//    case AbpLoginResultType.Success:
			//        {
			//            // cheat

			//            var userRoles = (await _userManager.GetRolesAsync(loginResult.User)).ToList();

			//            var principal = await _userClaimsPrincipalFactory.CreateAsync(loginResult.User);


			//            //await _signInManager.SignInAsync(loginResult.Identity, false);

			//            await _signInManager.SignInAsync(principal.Identity as ClaimsIdentity, false);

			//            if (!string.IsNullOrEmpty(ss) && ss.Equals("true", StringComparison.OrdinalIgnoreCase) && loginResult.Result == AbpLoginResultType.Success)
			//            {
			//                loginResult.User.SetSignInToken();
			//                returnUrl = AddSingleSignInParametersToReturnUrl(returnUrl, loginResult.User.SignInToken, loginResult.User.Id, loginResult.User.TenantId);
			//            }


			//            try
			//            {
			//                AuthenticateModel model = new AuthenticateModel()
			//                {
			//                    UserNameOrEmailAddress = loginResult.User.UserName,
			//                    RememberClient = true,
			//                    Password = "1"
			//                };

			//                var authenticateModel = await Authenticate(model, false);

			//                angularLoginCallback += authenticateModel.ImpersonateOutput.ImpersonationToken + ";status=success;userId=" + authenticateModel.ImpersonateOutput.UserId + ";TenantId=" + authenticateModel.ImpersonateOutput.TenancyId;

			//                return Redirect(angularLoginCallback);
			//            }
			//            catch
			//            {
			//                angularLoginCallback += ";status=fail";
			//                return Redirect(angularLoginCallback);
			//            }

			//            //return await Authenticate(model,false);
			//        }
			//    case AbpLoginResultType.UnknownExternalLogin:
			//    //return await RegisterForExternalLogin(externalLoginInfo);
			//    default:
			//        throw new Exception("Có lỗi xảy ra");
			//}
		}

		[HttpGet]
		[UnitOfWork]
		public IActionResult SignOutAdfs()
		{
			return Redirect(signoutLink + _appConfiguration["App:ServerRootAddress"] + "/api/TokenAuth/LoginAdfs");
		}


		#endregion
	}
}
