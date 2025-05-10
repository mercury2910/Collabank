using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Clusters.Dto;
using Collateral.gAMSPro.Utils;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Clusters
{
    public interface IClusterAppService : IApplicationService
    {
        Task<GetClusterDto> GetClusterById(int id);
        Task<PagedResultDto<ClusterEntity>> GetClusterListFilter(ClusterFilterDto input);
        Task<ResultDto> CreateCluster(CreateClusterDto input);
        Task<ResultDto> UpdateCluster(UpdateClusterDto input);
        Task<ResultDto> DeleteClusterById(int id);
        Task<ResultDto> ApproveCluster(int id);
        Task<ResultDto> AddUnitAndEmployeeToCluster(AddUnitAndEmployeeDto input);
    }
}
