using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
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
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace Common.gAMSPro.Workflows
{
	[AbpAuthorize]
    public class WorkflowAppService : gAMSProCoreAppServiceBase, IWorkflowAppService
    {
        private IRepository<CM_WORKFLOW, string> workflowRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<TL_MENU> menuRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public WorkflowAppService(IRepository<CM_WORKFLOW, string> workflowRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<TL_MENU> menuRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.workflowRepository = workflowRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
            this.menuRepository = menuRepository;
        }

        #region Public Method
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_WORKFLOW_ENTITY>> CM_WORKFLOW_Search(CM_WORKFLOW_ENTITY input)
        {
            var workflowQuery = workflowRepository.GetAll()
                .Where(x => input.FUNCTION_ID.IsNullOrWhiteSpace() || x.FUNCTION_ID.Equals(input.FUNCTION_ID))
                .Where(x => input.APPROVE_LEVEL.IsNullOrWhiteSpace() || x.APPROVE_LEVEL.Equals(input.APPROVE_LEVEL))
                .Where(x => input.STEP_NUMBERS == null || x.STEP_NUMBERS.Equals(input.STEP_NUMBERS))
                .Where(x => input.NEXT_LEVEL.IsNullOrWhiteSpace() || x.NEXT_LEVEL.Equals(input.NEXT_LEVEL))
                .Where(x => input.LIMIT_VALUE_FROM == null || x.LIMIT_VALUE_FROM.Equals(input.LIMIT_VALUE_FROM))
                .Where(x => input.LIMIT_VALUE_FROM_FROM == null || x.LIMIT_VALUE_FROM >= input.LIMIT_VALUE_FROM_FROM)
                .Where(x => input.LIMIT_VALUE_FROM_TO == null || x.LIMIT_VALUE_FROM <= input.LIMIT_VALUE_FROM_TO)
                .Where(x => input.LIMIT_VALUE_TO == null || x.LIMIT_VALUE_TO.Equals(input.LIMIT_VALUE_TO))
                .Where(x => input.LIMIT_VALUE_TO_FROM == null || x.LIMIT_VALUE_TO >= input.LIMIT_VALUE_TO_FROM)
                .Where(x => input.LIMIT_VALUE_TO_TO == null || x.LIMIT_VALUE_TO <= input.LIMIT_VALUE_TO_TO)
                .Where(x => input.RECORD_STATUS.IsNullOrWhiteSpace() || x.RECORD_STATUS.Equals(input.RECORD_STATUS))
                .Where(x => input.AUTH_STATUS.IsNullOrWhiteSpace() || x.AUTH_STATUS.Equals(input.AUTH_STATUS));

            var authStatusQuery = authStatusRepository.GetAll();
            var menuQuery = menuRepository.GetAll();
            var recordStatusQuery = allCodeRepository.GetAll().Where(x => x.CDNAME == AllCodeConsts.RECORD_STATUS);

            var query = from workflow in workflowQuery

                        join authStatus in authStatusQuery
                        on workflow.AUTH_STATUS equals authStatus.Id into authStatusInto
                        from authStatusOut in authStatusInto.DefaultIfEmpty()

                        join recordStatus in recordStatusQuery
                        on workflow.RECORD_STATUS equals recordStatus.CDVAL into recordStatusInto
                        from recordStatusOut in recordStatusInto.DefaultIfEmpty()

                        join menu in menuQuery
                        on workflow.FUNCTION_ID equals menu.MENU_LINK into menuInto
                        from menuOut in menuInto.DefaultIfEmpty()

                        select new
                        {
                            WORKFLOW = workflow,
                            authStatusOut.AUTH_STATUS_NAME,
                            menuOut.MENU_NAME,
                            RECORD_STATUS_NAME = recordStatusOut.CONTENT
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

            var items = query.ToList()
            .Select(x =>
            {
                var entity = ObjectMapper.Map<CM_WORKFLOW_ENTITY>(x.WORKFLOW);
                PropertyCopy.Copy(x, entity);
                return entity;
            }).ToList();

            return new PagedResultDto<CM_WORKFLOW_ENTITY>(totalRows, items);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_WORKFLOW_ToExcel(CM_WORKFLOW_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_WORKFLOW_Search(input);
            var list = result.Items.ToList();

            var no = 1;

            return CreateExcelPackage(
                $"BC_WORKFLOW_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Workflow"));
                    sheet.OutLineApplyStyle = true;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("WorkflowId"),
                        L("FunctionId"),
                        L("BranchType"),
                        L("StepNumbers"),
                        L("NextBranchType"),
                        L("LimitValueFrom"),
                        L("LimitValueTo"),
                        L("IsActive"),
                        L("AuthStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.WORKFLOW_ID,
                        item => item.MENU_NAME,
                        item => item.APPROVE_LEVEL,
                        item => item.STEP_NUMBERS,
                        item => item.NEXT_LEVEL,
                        item => item.LIMIT_VALUE_FROM,
                        item => item.LIMIT_VALUE_TO,
                        item => item.RECORD_STATUS_NAME,
                        item => item.AUTH_STATUS_NAME
                        );

                    for (var i = 1; i <= 9; i++)
                    {
                        sheet.Column(i).AutoFit();
                    }
                });
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_WORKFLOW_Ins(CM_WORKFLOW_ENTITY input)
        {
            input.WORKFLOW_ASSIGNs.ForEach(x => x.WORKFLOW_STEP = x.No);
            input.WORKFLOW_ASSIGN_XML = XmlHelper.ToXmlFromList(input.WORKFLOW_ASSIGNs);
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_WORKFLOW_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_WORKFLOW_Upd(CM_WORKFLOW_ENTITY input)
        {
            input.WORKFLOW_ASSIGNs.ForEach(x => x.WORKFLOW_STEP = x.No);
            input.WORKFLOW_ASSIGN_XML = XmlHelper.ToXmlFromList(input.WORKFLOW_ASSIGNs);
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_WORKFLOW_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.View)]

        public async Task<CM_WORKFLOW_ENTITY> CM_WORKFLOW_ById(string id)
        {
            var input = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_WORKFLOW_ENTITY>(CommonStoreProcedureConsts.CM_WORKFLOW_BYID, new
            {
                WORKFLOW_ID = id
            })).FirstOrDefault();
            if (input == null)
            {
                return null;
            }
            input.WORKFLOW_ASSIGNs = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_WORKFLOW_ASSIGN_ENTITY>(CommonStoreProcedureConsts.CM_WORKFLOW_ASSIGN_BYID, new
            {
                WORKFLOW_ID = id
            }));
            return input;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_WORKFLOW_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_WORKFLOW_APP, new
                {
                    P_WORKFLOW_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Workflow, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_WORKFLOW_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_WORKFLOW_DEL, new
                {
                    WORKFLOW_ID = id
                })).FirstOrDefault();
        }

        public async Task<CommonResult> CM_WORKFLOW_TRANSACTION_Reject(CM_WORKFLOW_REJECT_MODEL input)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_WORKFLOW_TRANSACTION_Reject,
                input)).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion


    }
}
