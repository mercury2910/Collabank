using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Branchs.Dto;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.CoreModule.Helper;
using Common.gAMSPro.Models;
using Core.gAMSPro;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace Common.gAMSPro.Branchs
{
	[AbpAuthorize]
    public class BranchAppService : gAMSProCoreAppServiceBase, IBranchAppService
    {
        private readonly IRepository<CM_BRANCH, string> branchRepository;
        private readonly IRepository<CM_ALLCODE> allCodeRepository;
        private readonly IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public BranchAppService(IRepository<CM_BRANCH, string> branchRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.branchRepository = branchRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method

        public async Task<PagedResultDto<CM_BRANCH_ENTITY>> CM_BRANCH_Search(CM_BRANCH_ENTITY input)
        {
            if(input.IsLoadAll != true)
            {
                input.BRANCH_LOGIN = GetCurrentBranchId();
            }
            return await storeProcedureProvider.GetPagingData<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_SEARCH, input);
        }

        public async Task<PagedResultDto<CM_BRANCH_ENTITY>> CM_BRANCH_GetAll(CM_BRANCH_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_GetAll, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_BRANCH_ToExcel(CM_BRANCH_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_BRANCH_GetAll(input);
            var list = result.Items.ToList();

            return CreateExcelPackage(
                $"BC_DONVI_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Users"));
                    sheet.OutLineApplyStyle = true;
                    var no = 1;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("RegionCode"),
                        L("RegionName"),
                        L("BranchCode"),
                        L("BranchName"),
                        L("Address"),
                        L("Tel"),
                        L("IsActive"),
                        L("AuthStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.REGION_CODE,
                        item => item.REGION_NAME,
                        item => item.BRANCH_CODE,
                        item => item.BRANCH_NAME,
                        item => item.ADDR,
                        item => item.TEL,
                        item => item.RECORD_STATUS_NAME,
                        item => item.AUTH_STATUS_NAME
                        );

                    for (var i = 1; i <= 9; i++)
                    {
                        sheet.Column(i).AutoFit();
                    }
                });
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Search)]

        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_Combobox()
        {
            var user = GetCurrentUser();
            string branchId = user.SubbrId;
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_COMBOBOX, new
                {
                    BRANCH_ID = branchId
                });

            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_BRANCH_Ins(CM_BRANCH_ENTITY input)
        {
            SetAuditForInsert(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_BRANCH_INS, input)).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_BRANCH_Upd(CM_BRANCH_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_BRANCH_UPD, input)).FirstOrDefault();
        }

        public async Task<CM_BRANCH_ENTITY> CM_BRANCH_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_BYID, new
            {
                BRANCH_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_BRANCH_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_BRANCH_APP, new
                {
                    P_BRANCH_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_BRANCH_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_BRANCH_DEL, new
                {
                    BRANCH_ID = id
                })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Create)]

        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_GetFatherList(string regionId, string branchType)
        {
            string branchId = GetCurrentBranchId();
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_GETFATHERLIST, new
                {
                    BRANCH_ID = branchId,
                    REGION_ID = regionId,
                    BRANCH_TYPE = branchType
                });

            return result;
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Create)]

        public async Task<CM_BRANCH_LEV_ENTITY> CM_BRANCH_Lev(string branchId)
        {
            CM_BRANCH_LEV_ENTITY model = new CM_BRANCH_LEV_ENTITY();

            await storeProcedureProvider.GetMultiData2(CommonStoreProcedureConsts.CM_BRANCH_LEV, new
            {
                BRANCH_ID = branchId
            }, (result) =>
            {
                model.Areas = result.Read<CM_BRANCH_ENTITY>().ToList();
                model.Branchs = result.Read<CM_BRANCH_ENTITY>().ToList();
                model.SubBranchs = result.Read<CM_BRANCH_ENTITY>().ToList();
                return true;
            });

            //var result = await storeProcedureProvider.GetMultiData2(CommonStoreProcedureConsts.CM_BRANCH_LEV, new
            //{
            //    BRANCH_ID = branchId
            //});

            //try
            //{
                
            //}
            //catch(Exception e)
            //{
            //    throw e;
            //}
            return model;
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Branch, gAMSProCorePermissions.Action.Create)]

        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_GetAllChild(string parentId)
        {
            if(parentId==null)
            {
                parentId = GetCurrentBranchId();
            }
            return await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_GETALLCHILD, new
                {
                    PARENT_ID = parentId
                });
        }
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_User_Search(CM_BRANCH_ENTITY input)
        {
            if (input.IsLoadAll != true)
            {
                input.BRANCH_LOGIN = GetCurrentBranchId();
            }
            return await storeProcedureProvider.GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_User_Search, input);
        }
        public async Task<List<CM_BRANCH_ENTITY>> CM_BRANCH_DEP_User_Search(CM_BRANCH_ENTITY input)
        {
            if (input.IsLoadAll != true)
            {
                input.BRANCH_LOGIN = GetCurrentBranchId();
            }
            return await storeProcedureProvider.GetDataFromStoredProcedure<CM_BRANCH_ENTITY>(CommonStoreProcedureConsts.CM_BRANCH_DEP_User_Search, input);
        }

        #endregion

        #region Private Method

        private string GetCurrentBranchId()
        {
            return GetClaimValue(AppConsts.USER_TLSUBBRID);
        }

        #endregion
    }
}
