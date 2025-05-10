using Abp.Application.Services;
using Collateral.gAMSPro.Files.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    public interface IFileService : IApplicationService
    {
        Task<ResultDto> CreateProcessFiles(List<CreateProcessFileDto> inputs);
        Task<List<ProcessFileEntity>> GetFilesHistoryByRequestId(int reqId);
    }
}