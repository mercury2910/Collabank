using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Clusters;
using Collateral.gAMSPro.Clusters.Dto;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ClusterController : CollateralControllerBase
    {
        private readonly IClusterAppService _clusterAppService;
        public ClusterController(IClusterAppService clusterAppService)
        {
            _clusterAppService = clusterAppService;
        }

        [HttpGet]
        public Task<GetClusterDto> GetClusterById(int id)
        {
            return _clusterAppService.GetClusterById(id);
        }

        [HttpGet]
        public Task<PagedResultDto<ClusterEntity>> GetClusterListFilter(ClusterFilterDto input)
        {
            return _clusterAppService.GetClusterListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateCluster([FromBody] CreateClusterDto input)
        {
            return _clusterAppService.CreateCluster(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateCluster([FromBody] UpdateClusterDto input)
        {
            return _clusterAppService.UpdateCluster(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteClusterById(int id)
        {
            return _clusterAppService.DeleteClusterById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveCluster(int id)
        {
            return _clusterAppService.ApproveCluster(id);
        }

        [HttpPatch]
        public Task<ResultDto> AddUnitAndEmployeeToCluster([FromBody] AddUnitAndEmployeeDto input)
        {
            return _clusterAppService.AddUnitAndEmployeeToCluster(input);
        }
    }
}
