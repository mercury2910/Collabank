using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Middlewares
{
    public class IpActionFilter
    {
        private readonly RequestDelegate _next;
        IMemoryCache memoryCache;

        public IpActionFilter(RequestDelegate next, IMemoryCache memoryCache)
        {
            _next = next;
            this.memoryCache = memoryCache;
        }

        public async Task Invoke(HttpContext context)
        {
            var headerHost = context.Request.Headers["Host"].FirstOrDefault();
            var headerOrigin = context.Request.Headers["Origin"].FirstOrDefault();

            this.memoryCache.Set("HeaderHost", headerHost);

            if (headerOrigin == null)
            {
                headerOrigin = context.Request.Headers["Referer"].FirstOrDefault();
            }

            await _next.Invoke(context);
        }
    }
}
