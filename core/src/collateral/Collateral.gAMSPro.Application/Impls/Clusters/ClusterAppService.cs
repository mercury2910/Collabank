using Abp.Application.Services.Dto;
using Abp.Authorization;
using Collateral.gAMSPro.Clusters.Dto;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;


namespace Collateral.gAMSPro.Clusters
{
    [AbpAuthorize]
    public class ClusterAppService : gAMSProCollateralAppServiceBase, IClusterAppService
    {
        private readonly IClusterService _clusterService;

        public ClusterAppService(IClusterService clusterService)
        {
            _clusterService = clusterService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.View)]
        public Task<GetClusterDto> GetClusterById(int id)
        {
            return _clusterService.GetClusterById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<ClusterEntity>> GetClusterListFilter(ClusterFilterDto clusterFilter)
        {
            return _clusterService.GetClusterListFilter(clusterFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateCluster(CreateClusterDto input)
        {
            return _clusterService.CreateCluster(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateCluster(UpdateClusterDto input)
        {
            return _clusterService.UpdateCluster(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteClusterById(int id)
        {
            return _clusterService.DeleteClusterById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveCluster(int id)
        {
            return _clusterService.ApproveCluster(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Cluster, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> AddUnitAndEmployeeToCluster(AddUnitAndEmployeeDto input)
        {
            return _clusterService.AddUnitAndEmployeeToCluster(input);
        }
        #endregion
    }
}
