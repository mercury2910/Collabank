using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.ReportTemplate;
using Common.gAMSPro.Intfs.ReportTemplate.Dto;
using Common.gAMSPro.Intfs.Workflows.Dto;
using Common.gAMSPro.Models;
using Common.gAMSPro.Workflows.Dto;
using Core.gAMSPro;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.ReportTemplate
{
	[AbpAuthorize]
    public class ReportTemplateAppService : gAMSProCoreAppServiceBase, IReportTemplateAppService
    {
        private IRepository<CM_REPORT_TEMPLATE, string> reportTemplateRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public ReportTemplateAppService(IRepository<CM_REPORT_TEMPLATE, string> reportTemplateRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.reportTemplateRepository = reportTemplateRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method

        public async Task<PagedResultDto<CM_REPORT_TEMPLATE_ENTITY>> CM_REPORT_TEMPLATE_Search(CM_REPORT_TEMPLATE_ENTITY input)
        {
            var reportTemplateQuery = reportTemplateRepository.GetAll()
                .Where(x => input.REPORT_TEMPLATE_NAME.IsNullOrWhiteSpace() || x.REPORT_TEMPLATE_NAME.ToLower().Contains(input.REPORT_TEMPLATE_NAME.ToLower()))
                .Where(x => input.REPORT_TEMPLATE_STORE.IsNullOrWhiteSpace() || x.REPORT_TEMPLATE_STORE.ToLower().Contains(input.REPORT_TEMPLATE_STORE.ToLower()))
                .Where(x => input.REPORT_TEMPLATE_CODE.IsNullOrWhiteSpace() || x.REPORT_TEMPLATE_CODE.ToLower().Contains(input.REPORT_TEMPLATE_CODE.ToLower()))
                .Where(x => input.NOTES.IsNullOrWhiteSpace() || x.NOTES.Equals(input.NOTES))
                .Where(x => input.RECORD_STATUS.IsNullOrWhiteSpace() || x.RECORD_STATUS.Equals(input.RECORD_STATUS))
                .Where(x => input.AUTH_STATUS.IsNullOrWhiteSpace() || x.AUTH_STATUS.Equals(input.AUTH_STATUS));

            var authStatusQuery = authStatusRepository.GetAll();
            var recordStatusQuery = allCodeRepository.GetAll().Where(x => x.CDNAME == AllCodeConsts.RECORD_STATUS);

            var query = from reportTemplate in reportTemplateQuery

                        join authStatus in authStatusQuery
                        on reportTemplate.AUTH_STATUS equals authStatus.Id into authStatusInto
                        from authStatusOut in authStatusInto.DefaultIfEmpty()

                        join recordStatus in recordStatusQuery
                        on reportTemplate.RECORD_STATUS equals recordStatus.CDVAL into recordStatusInto
                        from recordStatusOut in recordStatusInto.DefaultIfEmpty()


                        select new CM_REPORT_TEMPLATE_ENTITY()
                        {
                            REPORT_TEMPLATE_ID = reportTemplate.Id,
                            APPROVE_DT = reportTemplate.APPROVE_DT,
                            CHECKER_ID = reportTemplate.CHECKER_ID,
                            CREATE_DT = reportTemplate.CREATE_DT,
                            MAKER_ID = reportTemplate.MAKER_ID,
                            NOTES = reportTemplate.NOTES,
                            REPORT_TEMPLATE_CODE = reportTemplate.REPORT_TEMPLATE_CODE,
                            REPORT_TEMPLATE_NAME = reportTemplate.REPORT_TEMPLATE_NAME,
                            REPORT_TEMPLATE_STORE = reportTemplate.REPORT_TEMPLATE_STORE,
                            AUTH_STATUS = authStatusOut.AUTH_STATUS_NAME,
                            RECORD_STATUS = recordStatusOut.CONTENT
                        };

            var totalRows = await query.CountAsync();

            if (!input.Sorting.IsNullOrWhiteSpace())
            {
                query = query.OrderBy(input.Sorting);
            }

            if (input.MaxResultCount == -1)
            {
                input.SkipCount = 0;
                input.MaxResultCount = totalRows;
            }

            if (input.MaxResultCount > 0)
            {
                query = query.PageBy(input);
            }

            var items = query.ToList();

            return new PagedResultDto<CM_REPORT_TEMPLATE_ENTITY>(totalRows, items);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_REPORT_TEMPLATE_ToExcel(CM_REPORT_TEMPLATE_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_REPORT_TEMPLATE_Search(input);
            var list = result.Items.ToList();

            var no = 1;

            return CreateExcelPackage(
                $"BC_REPORT_TEMPLATE_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Workflow"));
                    sheet.OutLineApplyStyle = true;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("TemplateId"),
                        L("TemplateName"),
                        L("TemplateCode"),
                        L("TemplateStore"),
                        L("Notes"),
                        L("AuthStatus"),
                        L("IsActive")

                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.REPORT_TEMPLATE_ID,
                        item => item.REPORT_TEMPLATE_NAME,
                        item => item.REPORT_TEMPLATE_CODE,
                        item => item.REPORT_TEMPLATE_STORE,
                            item => item.NOTES,
                            item => item.AUTH_STATUS,
                            item => item.RECORD_STATUS
                            );

                    for (var i = 1; i <= 9; i++)
                    {
                        sheet.Column(i).AutoFit();
                    }
                });
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_Ins(CM_REPORT_TEMPLATE_ENTITY input)
        {
            //input.REPORT_TEMPLATE_DETAILs.ForEach(x => x.REPORT_TEMPLATE_STEP = x.No);
            input.REPORT_TEMPLATE_DETAIL_XML = XmlHelper.ToXML(input.REPORT_TEMPLATE_DETAILs);
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_Upd(CM_REPORT_TEMPLATE_ENTITY input)
        {
            //input.REPORT_TEMPLATE_DETAILs.ForEach(x => x.REPORT_TEMPLATE_STEP = x.No);
            input.REPORT_TEMPLATE_DETAIL_XML = XmlHelper.ToXML(input.REPORT_TEMPLATE_DETAILs);
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.View)]

        public async Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ById(string id)
        {
            var input = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_ENTITY>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_BYID, new
            {
                REPORT_TEMPLATE_ID = id
            })).FirstOrDefault();
            if (input == null)
            {
                return null;
            }
            input.REPORT_TEMPLATE_DETAILs = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_DETAIL_ENTITY>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DETAIL_BYTEMPLATEID, new
            {
                REPORT_TEMPLATE_ID = id
            }));
            return input;
        }


        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_REPORT_TEMPLATE_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_APP, new
                {
                    P_REPORT_TEMPLATE_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_REPORT_TEMPLATE_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DEL, new
                {
                    REPORT_TEMPLATE_ID = id
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.View)]

        public async Task<List<CM_REPORT_TEMPLATE_DETAIL_ENTITY>> CM_REPORT_TEMPLATE_DETAIL_ByTemplateId(string templateId)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_DETAIL_ENTITY>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DETAIL_BYTEMPLATEID, new
            {
                REPORT_TEMPLATE_ID = templateId
            }));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.View)]

        public async Task<CM_REPORT_TEMPLATE_ENTITY> CM_REPORT_TEMPLATE_ByCode(string templateCode)
        {
            var template = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_ENTITY>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_BYCODE, new
            {
                REPORT_TEMPLATE_CODE = templateCode
            })).FirstOrDefault();

            template.REPORT_TEMPLATE_DETAILs = await CM_REPORT_TEMPLATE_DETAIL_ByTemplateId(template.REPORT_TEMPLATE_ID);

            return template;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.View)]

        public async Task<CM_REPORT_TEMPLATE_DETAIL_ENTITY> CM_REPORT_TEMPLATE_DETAIL_DEFAULT_ByTemplateId(string templateId)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_DETAIL_ENTITY>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DETAIL_DEFAULT_BYTEMPLATEID, new
            {
                REPORT_TEMPLATE_ID = templateId
            })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_REPORT_TEMPLATE_DETAIL_Upd(CM_REPORT_TEMPLATE_DETAIL_ENTITY info)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DETAIL_UPD, new
            {
                REPORT_TEMPLATE_ID = info.REPORT_TEMPLATE_ID,
                REPORT_TEMPLATE_DETAIL_ID = info.REPORT_TEMPLATE_DETAIL_ID,
                REPORT_TEMPLATE_DETAIL_CONTENT = info.REPORT_TEMPLATE_DETAIL_CONTENT,
                IsDefault = info.IsDefault,
            })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ReportTemplate, gAMSProCorePermissions.Action.View)]

        public async Task<CM_REPORT_TEMPLATE_DETAIL_ENTITY> CM_REPORT_TEMPLATE_DETAIL_ById(string id)
        {
            var input = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REPORT_TEMPLATE_DETAIL>(CommonStoreProcedureConsts.CM_REPORT_TEMPLATE_DETAIL_BYID, new
            {
                REPORT_TEMPLATE_DETAIL_ID = id
            })).FirstOrDefault();
            if (input == null)
            {
                return null;
            }
            
            return ObjectMapper.Map<CM_REPORT_TEMPLATE_DETAIL_ENTITY>(input);
        }
        #endregion

        #region Private Method

        #endregion

    }
}
