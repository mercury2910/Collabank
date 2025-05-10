using Abp.AspNetCore.Mvc.Controllers;
using Abp.Dependency;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Common.gAMSPro.Web.Controllers
{
    public class CoreAmsProControllerBase : AbpController
    {
        protected static IHttpContextAccessor httpContextAccessor;
        public CoreAmsProControllerBase()
        {
            httpContextAccessor = IocManager.Instance.IocContainer.Resolve<IHttpContextAccessor>();
        }

        //protected override void OnException(ExceptionContext context)
        //{
        //    base.OnException(context);
        //}

    }
}
