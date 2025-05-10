using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.ReportTemplate.Dto;
using Common.gAMSPro.Workflows.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.ReportTemplate
{
    public interface IReportTemplateAppService: IApplicationService
    {
        Task<PagedResultDto<CM_REPORT_TEMPLATE_ENTITY>> CM_REPORT_TEMPLATE_Search(CM_REPORT_TEMPLATE_ENTITY input);
        Task<FileDto> CM_REPORT_TEMPLATE_ToExcel(CM_REPORT_TEMPLATE_ENTITY input);
        Task<InsertResult> CM_REPORT_TEMPLATE_Ins(CM_REPORT_TEMPLATE_ENTITY input);
        Task<InsertResult> CM_REPORT_TEMPLATE_Upd(CM_REPORT_TEMPLATE_ENTITY input);
        Task<CommonResult> CM_REPORT_TEMPLATE_Del(string id);
        Task<CommonResult> CM_REPORT_TEMPLATE_App(string id, string currentUserName);
        Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ById(string id);
        Task<List<CM_REPORT_TEMPLATE_DETAIL_ENTITY>> CM_REPORT_TEMPLATE_DETAIL_ByTemplateId(string templateId);
        Task<InsertResult> CM_REPORT_TEMPLATE_DETAIL_Upd(CM_REPORT_TEMPLATE_DETAIL_ENTITY info);
        Task<CM_REPORT_TEMPLATE_DETAIL_ENTITY> CM_REPORT_TEMPLATE_DETAIL_ById(string id);
        Task<CM_REPORT_TEMPLATE_DETAIL_ENTITY> CM_REPORT_TEMPLATE_DETAIL_DEFAULT_ByTemplateId(string templateId);
        Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ByCode(string templateCode);
    }
}
