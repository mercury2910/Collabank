using Common.gAMSPro.Impls.WfDefinitions.Dto;
using Common.gAMSPro.Intfs.WfDefinitions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class WfDefinitionController : CoreAmsProControllerBase
    {
        private readonly IWfDefinitionAppService wfDefinitionAppService;

        public WfDefinitionController(IWfDefinitionAppService wfDefinitionAppService)
        {
            this.wfDefinitionAppService = wfDefinitionAppService;
        }
        [HttpPost]
        public async Task<IDictionary<string, object>> WF_EXECUTE([FromBody]WfDefinitionParam param)
        {
            return await this.wfDefinitionAppService.WF_EXECUTE(param);
        }
    }
}
