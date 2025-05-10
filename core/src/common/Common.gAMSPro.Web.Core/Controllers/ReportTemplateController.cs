using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.ReportTemplate;
using Common.gAMSPro.Intfs.ReportTemplate.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ReportTemplateController: CoreAmsProControllerBase
    {
        private readonly IReportTemplateAppService reportTemplateAppService;

        public ReportTemplateController(IReportTemplateAppService reportTemplateAppService)
        {
            this.reportTemplateAppService = reportTemplateAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_REPORT_TEMPLATE_ENTITY>> CM_REPORT_TEMPLATE_Search([FromBody]CM_REPORT_TEMPLATE_ENTITY input)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_Search(input);
        }

        [HttpPost]
        public async Task<FileDto> CM_REPORT_TEMPLATE_ToExcel([FromBody]CM_REPORT_TEMPLATE_ENTITY input)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_ToExcel(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_Ins([FromBody]CM_REPORT_TEMPLATE_ENTITY input)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_Upd([FromBody]CM_REPORT_TEMPLATE_ENTITY input)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_Upd(input);
        }

        [HttpGet]
        public async Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ById(string id)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_REPORT_TEMPLATE_Del(string id)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_REPORT_TEMPLATE_App(string id, string currentUserName)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_App(id, currentUserName);
        }

        [HttpPost]
        public async Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ByCode(string templateCode)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_ByCode(templateCode);
        }

        [HttpGet]
        public async Task<List<CM_REPORT_TEMPLATE_DETAIL_ENTITY>> CM_REPORT_TEMPLATE_DETAIL_ByTemplateId(string templateId)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_DETAIL_ByTemplateId(templateId);
        }

        [HttpPost]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_DETAIL_Upd([FromBody]CM_REPORT_TEMPLATE_DETAIL_ENTITY info)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_DETAIL_Upd(info);

        }

        [HttpGet]
        public async Task<CM_REPORT_TEMPLATE_DETAIL_ENTITY> CM_REPORT_TEMPLATE_DETAIL_ById(string templateDetailId)
        {
            return await reportTemplateAppService.CM_REPORT_TEMPLATE_DETAIL_ById(templateDetailId);
        }
    }
}
