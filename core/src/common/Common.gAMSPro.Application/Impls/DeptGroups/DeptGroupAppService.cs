using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.DeptGroups.Dto;
using Common.gAMSPro.Models;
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

namespace Common.gAMSPro.DeptGroups
{
	[AbpAuthorize]
    public class DeptGroupAppService : gAMSProCoreAppServiceBase, IDeptGroupAppService
    {
        private IRepository<CM_DEPT_GROUP, string> deptGroupRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public DeptGroupAppService(IRepository<CM_DEPT_GROUP, string> deptGroupRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.deptGroupRepository = deptGroupRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method


        public async Task<PagedResultDto<CM_DEPT_GROUP_ENTITY>> CM_DEPT_GROUP_Search(CM_DEPT_GROUP_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_DEPT_GROUP_ENTITY>(CommonStoreProcedureConsts.CM_DEPT_GROUP_SEARCH, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Search)]
        public async Task<FileDto> CM_DEPT_GROUP_ToExcel(CM_DEPT_GROUP_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_DEPT_GROUP_Search(input);
            var list = result.Items.ToList();

            return CreateExcelPackage(
                $"BC_KHOI_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("DeptGroup"));
                    sheet.OutLineApplyStyle = true;
                    var no = 1;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("DeptGroupCode"),
                        L("DeptGroupName"),
                        L("Note"),
                        L("IsActive"),
                        L("ApproveStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.GROUP_CODE,
                        item => item.GROUP_NAME,
                        item => item.NOTES,
                        item => item.RECORD_STATUS_NAME,
                        item => item.AUTH_STATUS_NAME
                        );

                    for (var i = 1; i <= 9; i++)
                    {
                        sheet.Column(i).AutoFit();
                    }
                });
        }


        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_DEPT_GROUP_Ins(CM_DEPT_GROUP_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_DEPT_GROUP_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_DEPT_GROUP_Upd(CM_DEPT_GROUP_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_DEPT_GROUP_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.View)]

        public async Task<CM_DEPT_GROUP_ENTITY> CM_DEPT_GROUP_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_DEPT_GROUP_ENTITY>(CommonStoreProcedureConsts.CM_DEPT_GROUP_BYID, new
            {
                GROUP_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_DEPT_GROUP_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DEPT_GROUP_APP, new
                {
                    P_GROUP_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_DEPT_GROUP_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DEPT_GROUP_DEL, new
                {
                    GROUP_ID = id
                })).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion


    }
}
