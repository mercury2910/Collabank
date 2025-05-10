using Abp.Auditing;
using Abp.Domain.Repositories;
using Common.gAMSPro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
    public class HomeController : gAMSProControllerBase
    {
        public HomeController()
        {
        }
        [DisableAuditing]
        public IActionResult Index()
        {
            //CookieOptions option = new CookieOptions();

            //option.Expires = DateTime.Now.AddMilliseconds(100353500);
            //option.HttpOnly = true;

            //Response.Cookies.Append("asdasdsaf", "value", option);


			return RedirectToAction("Index", "Ui");
        }
    }
}
