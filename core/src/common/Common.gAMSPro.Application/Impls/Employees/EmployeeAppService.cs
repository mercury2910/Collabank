using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Employees.Dto;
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

namespace Common.gAMSPro.Employees
{
	[AbpAuthorize]
    public class EmployeeAppService : gAMSProCoreAppServiceBase, IEmployeeAppService
    {
        private IRepository<CM_EMPLOYEE, string> employeeRepository;
        private IRepository<CM_BRANCH, string> branchRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;
        private IRepository<CM_DEPARTMENT, string> departmentRepository;

        public EmployeeAppService(IRepository<CM_EMPLOYEE, string> employeeRepository,
            IRepository<CM_BRANCH, string> branchRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_DEPARTMENT, string> departmentRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.employeeRepository = employeeRepository;
            this.branchRepository = branchRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
            this.departmentRepository = departmentRepository;
        }

        #region Public Method
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Search)]
        public async Task<PagedResultDto<CM_EMPLOYEE_ENTITY>> CM_EMPLOYEE_Search(CM_EMPLOYEE_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_EMPLOYEE_ENTITY>(CommonStoreProcedureConsts.CM_EMPLOYEE_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_EMPLOYEE_Ins(CM_EMPLOYEE_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_EMPLOYEE_Upd(CM_EMPLOYEE_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.View)]

        public async Task<CM_EMPLOYEE_ENTITY> CM_EMPLOYEE_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_EMPLOYEE_ENTITY>(CommonStoreProcedureConsts.CM_EMPLOYEE_BYID, new
            {
                EMP_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_EMPLOYEE_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_APP, new
                {
                    P_EMP_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_EMPLOYEE_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_DEL, new
                {
                    EMP_ID = id
                })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Create)]

        public async Task<InsertResult> CM_EMPLOYEE_Ins_Mul(List<CM_EMPLOYEE_ENTITY> input)
        {
            if(input == null || input.Count == 0)
            {
                return new InsertResult()
                {
                    Result = "-1",
                    ErrorDesc = "Danh sách nhân viên tạo mới bị rỗng"
                };
            }
            input.ForEach(x => {
                SetAuditForInsert(x);
            });

            string xml = XmlHelper.ToXmlFromList(input);
            
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_INS_MUL,
                new
                {
                    Xml = xml
                })).FirstOrDefault();
            return result;
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Update)]

        public async Task<InsertResult> CM_EMPLOYEE_Upd_Mul(List<CM_EMPLOYEE_ENTITY> input)
        {
            input.ForEach(x =>
            {
                SetAuditForUpdate(x);
            });

            var xml = XmlHelper.ToXmlFromList(input);

            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_UPD_MUL,
                new
                {
                    Xml = xml
                }
                )).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Delete)]

        public async Task<CommonResult> CM_EMPLOYEE_Del_Mul(string ids)
        {
            return (await storeProcedureProvider
            .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_EMPLOYEE_DEL_MUL, new
            {
                EMP_IDS = ids
            })).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion
    }
}
