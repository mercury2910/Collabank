using Abp.Application.Services.Dto;
using Common.gAMSPro.ExecQuery;
using Common.gAMSPro.Intfs.ExecQuery.Dto;
using Common.gAMSPro.Web.Controllers;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CarMaster.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class BranchHDController : CoreAmsProControllerBase
    {
        readonly IExecQueryAppService execQueryAppService;

        public BranchHDController(IExecQueryAppService execQueryAppService)
        {
            this.execQueryAppService = execQueryAppService;
        }

        [HttpPost]
        public async Task<DataSet> CM_BRANCH_GET_ALL_HD([FromBody]ExecQueryDto queryString)
        {
            return await execQueryAppService.Execute(queryString.Content);
        }

        
    }
}
