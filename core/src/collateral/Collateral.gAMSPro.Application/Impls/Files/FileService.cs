using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Files.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    public class FileService : gAMSProCollateralAppServiceBase, IFileService
    {
        #region Public Method
        public async Task<List<ProcessFileEntity>> GetFilesHistoryByRequestId(int reqId)
        {
            var parameters = new { ReqId = reqId };
            var result = await storeProcedureProvider.GetDataFromStoredProcedure<ProcessFileEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_FILE_ByReqId, parameters);

            return result;
        }

        public async Task<ResultDto> CreateProcessFiles(List<CreateProcessFileDto> inputs)
        {
            var filesJson = new JsonDto { Json = JsonSerializer.Serialize(inputs) };

            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_FILE_Ins, filesJson)).FirstOrDefault();
            if (result.Result == "-1")
            {
                Log.Error($"An error occurred while uploading the files: {result.ErrorDesc}");
            }

            return result;
        }
        #endregion
    }
}
