using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Departments.Dto;
using Common.gAMSPro.Models;
using Core.gAMSPro;
using Core.gAMSPro.Consts;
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

namespace Common.gAMSPro.Departments
{
	[AbpAuthorize]
    public class DepartmentAppService : gAMSProCoreAppServiceBase, IDepartmentAppService
    {
        private IRepository<CM_DEPARTMENT, string> departmentRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;
        private IRepository<CM_BRANCH, string> branchRepository;

        public DepartmentAppService(IRepository<CM_DEPARTMENT, string> departmentRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_BRANCH, string> branchRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.departmentRepository = departmentRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
            this.branchRepository = branchRepository;
        }

        #region Public Method


        public async Task<PagedResultDto<CM_DEPARTMENT_ENTITY>> CM_DEPARTMENT_Search(CM_DEPARTMENT_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_DEPARTMENT_ENTITY>(CommonStoreProcedureConsts.CM_DEPARTMENT_SEARCH, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_DEPARTMENT_ToExcel(CM_DEPARTMENT_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_DEPARTMENT_Search(input);
            var list = result.Items.ToList();

            return CreateExcelPackage(
                $"BC_PHONG_BAN_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Department"));
                    sheet.OutLineApplyStyle = true;
                    var no = 1;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("DepartmentCode"),
                        L("DepartmentName"),
                        L("BranchCode"),
                        L("DaoCode"),
                        L("DaoName"),
                        L("PhoneNumber"),
                        L("Note"),
                        L("IsActive"),
                        L("ApproveStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.DEP_CODE,
                        item => item.DEP_NAME,
                        item => item.BRANCH_CODE,
                        item => item.DAO_CODE,
                        item => item.DAO_NAME,
                        item => item.TEL,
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


        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_DEPARTMENT_Ins(CM_DEPARTMENT_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_DEPARTMENT_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_DEPARTMENT_Upd(CM_DEPARTMENT_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_DEPARTMENT_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.View)]

        public async Task<CM_DEPARTMENT_ENTITY> CM_DEPARTMENT_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_DEPARTMENT_ENTITY>(CommonStoreProcedureConsts.CM_DEPARTMENT_BYID, new
            {
                DEP_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_DEPARTMENT_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DEPARTMENT_APP, new
                {
                    P_DEP_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Department, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_DEPARTMENT_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_DEPARTMENT_DEL, new
                {
                    DEP_ID = id
                })).FirstOrDefault();
        }

        
        public async Task<List<CM_DEPARTMENT_ENTITY>> CM_DEPARTMENT_By_BRANCH_ID(string BRANCH_ID,string USER_LOGIN)
        {
            return await storeProcedureProvider
                  .GetDataFromStoredProcedure<CM_DEPARTMENT_ENTITY>(CommonStoreProcedureConsts.CM_DEPARTMENT_By_BRANCH_ID, new { P_BRANCH_ID= BRANCH_ID, P_USER_LOGIN= USER_LOGIN });
        }

        #endregion

        #region Private Method

        #endregion


    }
}
