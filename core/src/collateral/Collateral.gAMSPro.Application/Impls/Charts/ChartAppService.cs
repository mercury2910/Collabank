using Abp.Authorization;
using Collateral.gAMSPro.Charts.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Charts
{
    [AbpAuthorize]
    public class ChartAppService : gAMSProCollateralAppServiceBase, IChartAppService
    {
        private IChartService _chartService;

        public ChartAppService(IChartService chartService)
        {
            _chartService = chartService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<List<RequestColumnChartDto>> GetColumnChart(NumsRequestFilter chartFilter)
        {
            return _chartService.GetColumnChart(chartFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Search)]
        public Task<List<RequestTypePieChartDto>> GetPieChart(NumsRequestTypeFilter chartFilter)
        {
            return _chartService.GetPieChart(chartFilter);
        }

        #endregion
    }
}