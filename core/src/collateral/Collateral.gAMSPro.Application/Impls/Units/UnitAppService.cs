using System.Threading.Tasks;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Units.Dto;
using Abp.Authorization;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.Units
{
    [AbpAuthorize]
    public class UnitAppService : gAMSProCollateralAppServiceBase, IUnitAppService
    {
        private readonly IUnitService _unitService;
        public UnitAppService(IUnitService unitService)
        {
            _unitService = unitService;
        }

        #region Public Method

        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Search)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.UnitHead, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Search)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Manager, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Search)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Staff, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Search)]
        public Task<List<string>> GetUnitNameList()
        {
            return _unitService.GetUnitNameList();
        }

        public Task<PagedResultDto<GetUnitDto>> GetUnitListFilter(UnitListFilterDto unitFilter)
        {
            return _unitService.GetUnitListFilter(unitFilter);
        }
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Create)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.UnitHead, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Create)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Manager, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateUnit(CreateUnitDto input)
        {
            return _unitService.CreateUnit(input);
        }

        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Update)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.UnitHead, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Update)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Manager, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateUnit(UpdateUnitDto input)
        {
            return _unitService.UpdateUnit(input);
        }

        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Delete)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.UnitHead, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Delete)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Manager, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteUnitById(int id)
        {
            return _unitService.DeleteUnitById(id);
        }

        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Approve)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.UnitHead, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Approve)]
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Manager, gAMSProCorePermissions.Page.Unit, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveUnit(int id)
        {
            return _unitService.ApproveUnit(id);
        }

        #endregion
    }
}
