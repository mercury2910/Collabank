using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Divisions.Dto;
using Common.gAMSPro.Models;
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

namespace Common.gAMSPro.Divisions
{
	[AbpAuthorize]
    public class DivisionAppService : gAMSProCoreAppServiceBase, IDivisionAppService
    {
        private IRepository<CM_DIVISION, string> divisionRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;
        private IRepository<CM_BRANCH, string> branchRepository;

        public DivisionAppService(IRepository<CM_DIVISION, string> divisionRepository,
                                IRepository<CM_ALLCODE> allCodeRepository,
                                 IRepository<CM_BRANCH, string> branchRepository,
                                IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.divisionRepository = divisionRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
            this.branchRepository = branchRepository;
        }

        #region Public Method


        public async Task<PagedResultDto<CM_DIVISION_ENTITY>> CM_DIVISION_Search(CM_DIVISION_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_DIVISION_ENTITY>(CommonStoreProcedureConsts.CM_DIVISION_SEARCH, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_DIVISION_ToExcel(CM_DIVISION_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_DIVISION_Search(input);
            var list = result.Items.ToList();

            var no = 1;

            return CreateExcelPackage(
                $"BC_DIA_DIEM_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Division"));
                    sheet.OutLineApplyStyle = true;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("DivisionCode"),
                        L("DivisionName"),
                        L("BranchCode"),
                        L("Address"),
                        L("Note"),
                        L("IsActive"),
                        L("AuthStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.DIV_CODE,
                        item => item.DIV_NAME,
                        item => item.BRANCH_CODE,
                        item => item.ADDR,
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

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Division, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> CM_DIVISION_Ins(CM_DIVISION_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_DIVISION_INS, input));
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Division, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> CM_DIVISION_Upd(CM_DIVISION_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_DIVISION_UPD, input));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.View)]

        public async Task<CM_DIVISION_ENTITY> CM_DIVISION_ById(string id)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<CM_DIVISION_ENTITY>(CommonStoreProcedureConsts.CM_DIVISION_BYID, new
            {
                DIV_ID = id
            })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.DeptGroup, gAMSProCorePermissions.Action.View)]

        public async Task<List<CM_DIVISION_ENTITY>> CM_DIVISION_GETALLCHILD(string parentId)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<CM_DIVISION_ENTITY>(CommonStoreProcedureConsts.CM_DIVISION_GETALLCHILD, new
            {
                PARENT_ID = parentId
            }));
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Division, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_DIVISION_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DIVISION_APP, new
                {
                    P_DIV_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Division, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_DIVISION_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DIVISION_DEL, new
                {
                    DIV_ID = id
                })).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion

    }
}
