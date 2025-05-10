using Abp.Auditing;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Configuration.Startup;
using Abp.Domain.Repositories;
using Abp.UI;
using Common.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Accounts;
using GSOFTcore.gAMSPro.Authorization.Accounts.Dto;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Identity;
using GSOFTcore.gAMSPro.MultiTenancy;
using GSOFTcore.gAMSPro.Web.Models.Ui;
using GSOFTcore.gAMSPro.Web.Session;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
    public class UiController : gAMSProControllerBase
    {

        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IMultiTenancyConfig _multiTenancyConfig;
        private readonly IAccountAppService _accountAppService;
        private readonly LogInManager _logInManager;
        private readonly SignInManager _signInManager;
        private readonly AbpLoginResultTypeHelper _abpLoginResultTypeHelper;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IRepository<User, long> _userRepository;


        public UiController(
            IPerRequestSessionCache sessionCache,
            IMultiTenancyConfig multiTenancyConfig,
            IAccountAppService accountAppService,
            LogInManager logInManager,
            SignInManager signInManager,
            IHostingEnvironment env,
            IRepository<User, long> userRepository,
            AbpLoginResultTypeHelper abpLoginResultTypeHelper)
        {
            _sessionCache = sessionCache;
            _multiTenancyConfig = multiTenancyConfig;
            _accountAppService = accountAppService;
            _logInManager = logInManager;
            _signInManager = signInManager;
            _abpLoginResultTypeHelper = abpLoginResultTypeHelper;
            _appConfiguration = env.GetAppConfiguration();
            _userRepository = userRepository;
        }

        [DisableAuditing]
        public async Task<IActionResult> Index()
        {
            var model = new HomePageModel
            {
                LoginInformation = await _sessionCache.GetCurrentLoginInformationsAsync(),
                IsMultiTenancyEnabled = _multiTenancyConfig.IsEnabled
            };

            if (model.LoginInformation?.User == null)
            {
                return RedirectToAction("Login");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult AdfsLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdfsLogin(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Page("./AdfsLogin", pageHandler: "Callback", values: new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        [HttpGet]
        public async Task<IActionResult> AutoLogin()
        {
            LoginModel model = new LoginModel()
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe",
                RememberMe = true
            };

            var loginResult = await GetLoginResultAsync(model.UserNameOrEmailAddress, model.Password, model.TenancyName);

            if (loginResult.User.ShouldChangePasswordOnNextLogin)
            {
                throw new UserFriendlyException(L("RequiresPasswordChange"));
            }

            var signInResult = await _signInManager.SignInOrTwoFactorAsync(loginResult, model.RememberMe);

            if (signInResult.RequiresTwoFactor)
            {
                throw new UserFriendlyException(L("RequiresTwoFactorAuth"));
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            try
            {
                if (model.TenancyName != null)
                {
                    var isTenantAvailable = await _accountAppService.IsTenantAvailable(new IsTenantAvailableInput
                    {
                        TenancyName = model.TenancyName
                    });

                    switch (isTenantAvailable.State)
                    {
                        case TenantAvailabilityState.InActive:
                            throw new UserFriendlyException(L("TenantIsNotActive", model.TenancyName));
                        case TenantAvailabilityState.NotFound:
                            throw new UserFriendlyException(L("ThereIsNoTenantDefinedWithName{0}", model.TenancyName));
                    }
                }
                var requiredPassword = _appConfiguration.GetValue<bool>("IdentityServer:RequiredPassword");

                AbpLoginResult<Tenant, User> loginResult = null;

                if (!requiredPassword)
                {
                    
                    var user = await _userRepository.GetAll().Where(x => x.UserName == model.UserNameOrEmailAddress).FirstOrDefaultAsync();
                    await _signInManager.SignInAsync(user, false);
                }
                else
                {
                    var user_ad = await _userRepository.GetAll().Where(
                        x => x.UserName == model.UserNameOrEmailAddress).FirstOrDefaultAsync();
                    loginResult = await GetLoginResultAsync(model.UserNameOrEmailAddress, model.Password, model.TenancyName);
                    if (loginResult.User.ShouldChangePasswordOnNextLogin)
                    {
                        throw new UserFriendlyException(L("RequiresPasswordChange"));
                    }

                    var signInResult = await _signInManager.SignInOrTwoFactorAsync(loginResult, model.RememberMe);

                    if (signInResult.RequiresTwoFactor)
                    {
                        throw new UserFriendlyException(L("RequiresTwoFactorAuth"));
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return View(model);
            }
        }

        public async Task<ActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index");
        }

        private async Task<AbpLoginResult<Tenant, User>> GetLoginResultAsync(string usernameOrEmailAddress, string password, string tenancyName)
        {
            var loginResult = await _logInManager.LoginAsync(usernameOrEmailAddress, password, tenancyName);

            switch (loginResult.Result)
            {
                case AbpLoginResultType.Success:
                    return loginResult;
                default:
                    throw _abpLoginResultTypeHelper.CreateExceptionForFailedLoginAttempt(loginResult.Result, usernameOrEmailAddress, tenancyName);
            }
        }
    }
}