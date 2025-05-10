using Abp.AspNetCore.Mvc.Controllers;
using Abp.Dependency;
using Microsoft.AspNetCore.Http;

namespace Collateral.gAMSPro.Web.Controllers
{
    public class CollateralControllerBase : AbpController
    {
        protected static IHttpContextAccessor httpContextAccessor;
        public CollateralControllerBase()
        {
            httpContextAccessor = IocManager.Instance.IocContainer.Resolve<IHttpContextAccessor>();
        }

        //protected override void OnException(ExceptionContext context)
        //{
        //    base.OnException(context);
        //}

    }
}
