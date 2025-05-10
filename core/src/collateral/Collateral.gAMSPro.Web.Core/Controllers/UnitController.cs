using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Units;
using Collateral.gAMSPro.Units.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class UnitController : CollateralControllerBase
    {
        private readonly IUnitAppService _unitAppService;
        public UnitController(IUnitAppService unitAppService)
        {
            _unitAppService = unitAppService;
        }

        [HttpGet]
        public Task<List<string>> GetUnitNameList()
        {
            return _unitAppService.GetUnitNameList();
        }

        [HttpGet]
        public Task<PagedResultDto<GetUnitDto>> GetUnitListFilter(UnitListFilterDto unitFilter)
        {
            return _unitAppService.GetUnitListFilter(unitFilter);
        }

        [HttpPost]
        public Task<ResultDto> CreateUnit([FromBody] CreateUnitDto input)
        {
            return _unitAppService.CreateUnit(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateUnit([FromBody] UpdateUnitDto input)
        {
            return _unitAppService.UpdateUnit(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteUnitById(int id)
        {
            return _unitAppService.DeleteUnitById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveUnit(int id)
        {
            return _unitAppService.ApproveUnit(id);
        }
    }
}
