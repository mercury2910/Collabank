using Abp.Application.Services.Dto;
using Abp.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Locations
{
    [AbpAuthorize]
    public class LocationAppService : gAMSProCollateralAppServiceBase, ILocationAppService
    {
        private ILocationService _locationService;

        public LocationAppService(ILocationService locationService)
        {
            _locationService = locationService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.View)]
        public Task<LocationEntity> GetLocationById(int id)
        {
            return _locationService.GetLocationById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Search)]
        public Task<List<string>> GetLocationNameList()
        {
            return _locationService.GetLocationNameList();    
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<LocationEntity>> GetLocationListFilter(LocationFilterDto LocationFilter)
        {
            return _locationService.GetLocationListFilter(LocationFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateLocation(CreateLocationDto input)
        {
            return _locationService.CreateLocation(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateLocation(UpdateLocationDto input)
        {
            return _locationService.UpdateLocation(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteLocationById(int id)
        {
            return _locationService.DeleteLocationById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Location, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveLocation(int id)
        {
            return _locationService.ApproveLocation(id);
        }

        #endregion
    }
}
