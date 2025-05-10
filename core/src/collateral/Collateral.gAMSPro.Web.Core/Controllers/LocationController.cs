using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Locations;
using Collateral.gAMSPro.Locations.Dto;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class LocationController : CollateralControllerBase
    {
        private readonly ILocationAppService _locationAppService;
        public LocationController(ILocationAppService locationAppService)
        {
            _locationAppService = locationAppService;
        }

        [HttpGet]
        public Task<LocationEntity> GetLocationById(int id)
        {
            return _locationAppService.GetLocationById(id);
        }

        [HttpGet]
        public Task<List<string>> GetLocationNameList()
        {
            return _locationAppService.GetLocationNameList();
        }

        [HttpGet]
        public Task<PagedResultDto<LocationEntity>> GetLocationListFilter(LocationFilterDto input)
        {
            return _locationAppService.GetLocationListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateLocation([FromBody] CreateLocationDto input)
        {
            return _locationAppService.CreateLocation(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateLocation([FromBody] UpdateLocationDto input)
        {
            return _locationAppService.UpdateLocation(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteLocationById(int id)
        {
            return _locationAppService.DeleteLocationById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveLocation(int id)
        {
            return _locationAppService.ApproveLocation(id);
        }
    }
}
