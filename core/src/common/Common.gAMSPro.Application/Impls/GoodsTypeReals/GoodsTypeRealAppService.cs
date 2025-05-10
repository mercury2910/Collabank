using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.GoodsTypeReals.Dto;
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

namespace Common.gAMSPro.GoodsTypeReals
{
	[AbpAuthorize]
    public class GoodsTypeRealAppService : gAMSProCoreAppServiceBase, IGoodsTypeRealAppService
    {
        private IRepository<CM_GOODSTYPE_REAL, string> goodsTypeRealRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public GoodsTypeRealAppService(IRepository<CM_GOODSTYPE_REAL, string> goodsTypeRealRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.goodsTypeRealRepository = goodsTypeRealRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_GOODSTYPE_REAL_ENTITY>> CM_GOODSTYPE_REAL_Search(CM_GOODSTYPE_REAL_ENTITY input)
        {
            return await storeProcedureProvider
                .GetPagingData<CM_GOODSTYPE_REAL_ENTITY>(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_SEARCH, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Search)]

        public async Task<FileDto> CM_GOODSTYPE_REAL_ToExcel(CM_GOODSTYPE_REAL_ENTITY input)
        {
            input.MaxResultCount = -1;
            var result = await CM_GOODSTYPE_REAL_Search(input);
            var list = result.Items.ToList();

            var no = 1;

            return CreateExcelPackage(
                $"BC_LOAI_HANG_HOA_{Guid.NewGuid().ToString()}.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("GoodsTypeReal"));
                    sheet.OutLineApplyStyle = true;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("GoodsTypeRealCode"),
                        L("GoodsTypeRealName"),
                        L("Note"),
                        L("IsActive"),
                        L("AuthStatus")
                        );

                    AddObjects(
                        sheet, 2, list,
                        item => no++,
                        item => item.GD_RETYPE_CODE,
                        item => item.TYPE_NAME,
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

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Ins(CM_GOODSTYPE_REAL_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_INS, input));
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Upd(CM_GOODSTYPE_REAL_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_UPD, input));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.View)]

        public async Task<CM_GOODSTYPE_REAL_ENTITY> CM_GOODSTYPE_REAL_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_GOODSTYPE_REAL_ENTITY>(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_BYID, new
            {
                GD_RETYPE_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Approve)]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Appr(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_APPR, new
                {
                    P_GD_RETYPE_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                }));
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.GoodsTypeReal, gAMSProCorePermissions.Action.Delete)]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Del(string id)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_GOODSTYPE_REAL_DEL, new
                {
                    GD_RETYPE_ID = id
                }));
        }

        #endregion

        #region Private Method

        #endregion


    }
}
