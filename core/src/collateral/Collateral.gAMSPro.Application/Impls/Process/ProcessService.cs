using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Consts;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using Abp.Domain.Entities;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Serilog;
using Collateral.gAMSPro.Exceptions;

namespace Collateral.gAMSPro.Process
{
    public class ProcessService : gAMSProCollateralAppServiceBase, IProcessService
    {
        private IRepository<TSDB_PROCESS, int> _processRepository;

        public ProcessService(IRepository<TSDB_PROCESS, int> processRepository)
        {
            _processRepository = processRepository;
        }

        #region Public Method

        public async Task<ProcessEntity> GetProcessEntityById(int id)
        {
            var processEntity = await _processRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            var processDto = ObjectMapper.Map<ProcessEntity>(processEntity);
            return processDto;
        }

        public async Task<GetProcessDto> GetProcessById(int processId)
        {
            var parameter = new { Id = processId };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ById, parameter)).FirstOrDefault();

            return result;
        }

        public async Task<List<GetProcessDto>> GetProcessByIds(List<int> processIds)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(processIds) };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ByIds, parameter);

            return result;
        }

        public async Task<List<GetProcessDto>> GetProcessByReqId(int reqId)
        {
            var parameter = new { ReqId = reqId };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ByReqId, parameter);

            return result;
        }

        public async Task<PagedResultDto<GetProcessDto>> GetProcessListFilter(ProcessListFilterDto processFilter)
        {
            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_Search, processFilter);

            return new PagedResultDto<GetProcessDto>
            {
                TotalCount = result.Any() ? result.First().TotalCount : 0,
                Items = result
            };
        }

        public async Task<ResultDto> CreateProcesses(List<CreateProcessDto> inputs)
        {
            var firstReqId = inputs[0].ReqId;

            foreach (var input in inputs)
            {
                // Check if all ReqId in inputs are the same
                if (input.ReqId != firstReqId)
                {
                    return Result.Failure(ProcessErrors.InsertForUniqueRequest);
                }
                SetAuditForCreateDto(input);
            }

            var processesJson = new JsonDto { Json = JsonSerializer.Serialize(inputs) };

            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_Ins, processesJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("Thees processes with input: {@CreateProcessInput} can not create. Error: {@Error}", inputs, result.ErrorDesc);
                return Result.Failure(ProcessErrors.InsertFailure);
            }

            return result;
        }



        public async Task<ResultDto> UpdateProcess(List<UpdateProcessDto> inputs)
        {
            // Serialize the inputs
            string mappedProcess = JsonSerializer.Serialize(inputs);
            var processListJson = new JsonDto { Json = mappedProcess };

            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_Upd, processListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("Thees processes with input: {@UpdateProcessInput} can not update. Error: {@Error}", inputs, result.ErrorDesc);
                return Result.Failure(ProcessErrors.UpdateFailure);
            }

            return result;
        }


        public async Task<ResultDto> DeleteProcessByIds(List<int> ids)
        {
            string deleteProcess = JsonSerializer.Serialize(ids);
            var deleteProcessListJson =  new JsonDto { Json = deleteProcess };

            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_Del, deleteProcessListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("Thees processes with input: {@DeleteProcessInput} can not update. Error: {@Error}", ids, result.ErrorDesc);
                return Result.Failure(ProcessErrors.DeleteFailure);
            }
            return result;
        }

        #endregion
    }
}