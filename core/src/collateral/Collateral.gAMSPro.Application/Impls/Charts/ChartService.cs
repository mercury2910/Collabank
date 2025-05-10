using Collateral.gAMSPro.Charts.Dto;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Charts
{
    public class ChartService: gAMSProCollateralAppServiceBase, IChartService
    {
        public async Task<List<RequestColumnChartDto>> GetColumnChart(NumsRequestFilter chartFilter)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(chartFilter) };
            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<RequestColumnChartDto>(collateralStoreProcedureConsts.TSDB_CHART_Column, parameter);

            return result;
        }

        public async Task<List<RequestTypePieChartDto>> GetPieChart(NumsRequestTypeFilter chartFilter)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(chartFilter) };
            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<RequestTypeResultDto>(collateralStoreProcedureConsts.TSDB_CHART_Pie, parameter);

            var totalRequestTypes = result.Sum(reqType => reqType.TotalCount);

            var percentages = result.Select(reqType => (double)reqType.TotalCount * 100 / totalRequestTypes).ToList();

            var roundedPercentages = new List<int>();
            var roundUpIndices = new List<int>();

            for (int i = 0; i < percentages.Count; i++)
            {
                var percentage = percentages[i];
                var roundedPercentage = (int)Math.Floor(percentage);
                roundedPercentages.Add(roundedPercentage);

                if (percentage - roundedPercentage >= 0.5)
                {
                    roundUpIndices.Add(i);
                }
            }

            var totalRoundedPercentage = roundedPercentages.Sum();
            var diff = 100 - totalRoundedPercentage;

            foreach (var index in roundUpIndices.Take(diff))
            {
                roundedPercentages[index]++;
            }

            return result.Select((reqType, i) => new RequestTypePieChartDto
            {
                ReqTypeName = reqType.ReqTypeName,
                Percentage = roundedPercentages[i]
            }).ToList();
        }
    }
}
