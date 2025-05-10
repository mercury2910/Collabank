using Abp.Application.Services;
using Collateral.gAMSPro.Charts.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Charts
{
    public interface IChartAppService : IApplicationService 
    {
        Task<List<RequestColumnChartDto>> GetColumnChart(NumsRequestFilter chartFilter);
        Task<List<RequestTypePieChartDto>> GetPieChart(NumsRequestTypeFilter chartFilter);
    }
}
