using Abp.Application.Services.Dto;
using Common.gAMSPro.Branchs;
using Common.gAMSPro.Branchs.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class BranchController : CoreAmsProControllerBase
    {
        private readonly IBranchAppService branchAppService;
        public BranchController(IBranchAppService branchAppService)
        {
            this.branchAppService = branchAppService;
        }

        [HttpGet]
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_Combobox()
        {
            return await branchAppService.CM_BRANCH_Combobox();
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_BRANCH_ENTITY>> CM_BRANCH_Search([FromBody]CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_Search(input);
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_BRANCH_ENTITY>> CM_BRANCH_GetAll([FromBody] CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_GetAll(input);
        }

        [HttpPost]
        public async Task<FileDto> CM_BRANCH_ToExcel([FromBody]CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_ToExcel(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_BRANCH_Ins([FromBody]CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_BRANCH_Upd([FromBody]CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_Upd(input);
        }

        [HttpGet]
        public async Task<CM_BRANCH_ENTITY> CM_BRANCH_ById(string id)
        {
            return await branchAppService.CM_BRANCH_ById(id);
        }

        [HttpGet]
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_GetFatherList(string regionId, string branchType)
        {
            return await branchAppService.CM_BRANCH_GetFatherList(regionId, branchType);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_BRANCH_Del(string id)
        {
            return await branchAppService.CM_BRANCH_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_BRANCH_App(string id, string currentUserName)
        {
            return await branchAppService.CM_BRANCH_App(id, currentUserName);
        }

        [HttpGet]
        public async Task<CM_BRANCH_LEV_ENTITY> CM_BRANCH_Lev(string branchId)
        {
            return await branchAppService.CM_BRANCH_Lev(branchId);
        }

        [HttpGet]
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_GetAllChild(string parentId)
        {
            return await branchAppService.CM_BRANCH_GetAllChild(parentId);
        }

        [HttpPost]
        public IDictionary<string, List<List<int>>> GetListData([FromBody]DataSet dts)
        {
            return null;
        }
        [HttpPost]
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_User_Search([FromBody] CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_User_Search(input);
        }
        [HttpPost]
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_DEP_User_Search([FromBody] CM_BRANCH_ENTITY input)
        {
            return await branchAppService.CM_BRANCH_DEP_User_Search(input);
        }
    }
}
