using Abp.Domain.Repositories;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Utils;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Process.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Files;
using Collateral.gAMSPro.Files.Dto;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Exceptions;
using Serilog;

namespace Collateral.gAMSPro.ProcessHistory
{
    public class ProcessHistoryService : gAMSProCollateralAppServiceBase, IProcessHistoryService
    {
        private IRepository<TSDB_PROCESS_HISTORY, int> _processHistoryRepository;
        private readonly IFileService _fileService;
        private readonly ICacheService _cacheService;

        public ProcessHistoryService(
            IRepository<TSDB_PROCESS_HISTORY, int> processHistoryRepository,
            IFileService fileService,
            ICacheService cacheService
        )
        {
            _processHistoryRepository = processHistoryRepository;
            _fileService = fileService;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<PagedResultDto<GetProcessHistoryDto>> GetProcessHistoryListFilter(ProcessHistoryFilterDto processHistoryFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(processHistoryFilter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessHistoryListFilterKey(processHistoryFilter.ReqId, filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<GetProcessHistoryDto>>(cacheKey);


            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var histories = await storeProcedureProvider.GetDataFromStoredProcedure<GetProcessHistoryDto>(collateralStoreProcedureConsts.TSDB_PROCESS_HISTORY_Search, processHistoryFilter);
                var images = await _fileService.GetFilesHistoryByRequestId(processHistoryFilter.ReqId);

                // Use a dictionary for faster lookup
                var imagesDictionary = images.GroupBy(x => x.ProcessHistoryId).ToDictionary(g => g.Key, g => g.Select(x => x.FileId).ToList());

                foreach (var history in histories)
                {
                    if (imagesDictionary.TryGetValue(history.Id, out var imageList))
                    {
                        history.Images = imageList;
                    }
                }

                result = new PagedResultDto<GetProcessHistoryDto>
                {
                    TotalCount = histories.FirstOrDefault()?.TotalCount ?? 0,
                    Items = histories
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId)
        {
            var parameters = new { ProcessId = processId };

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetHistoryByProcessIdKey(processId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<GetProcessRequestHistoryDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var history = await storeProcedureProvider.GetDataFromStoredProcedure<ProcessRequestHistoryDto>(collateralStoreProcedureConsts.TSDB_PROCESS_HISTORY_ByProcessId, parameters);
                result = history
                    .GroupBy(x => new { x.StepName, x.PostStatusName })
                    .Select(g => new GetProcessRequestHistoryDto
                    {
                        StepName = g.Key.StepName,
                        StatusName = g.Key.PostStatusName,
                        Histories = g.Select(x => new History
                        {
                            Id = x.Id,
                            LocationName = x.LocationName,
                            Address = x.Address,
                            Coordinates = x.Coordinates,
                            ExecEmployeeName = x.ExecEmployeeName,
                            ReqUnitName = x.ReqUnitName,
                            ExecUnitName = x.ExecUnitName,
                            PreStatusName = x.PreStatusName,
                            PostStatusName = x.PostStatusName,
                            ActionName = x.ActionName,
                            ExecTime = x.ExecTime,
                            RequiredCompletionTime = x.RequiredCompletionTime,
                            CreationTime = x.CreationTime,
                            LastModificationTime = x.LastModificationTime
                        }).ToList()
                    }).ToList();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateProcessHistory(CreateProcessHistoryDto input)
        {
            SetAuditForCreateDto(input);

            var inputString = JsonSerializer.Serialize(input);
            var historyJson = new JsonDto { Json = inputString };
            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_HISTORY_Ins, historyJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("The history with input: {@CreateProcessHistoryInput} can not create. Error: {@Error}", input, result.ErrorDesc);
                return Result.Failure(HistoryErrors.InsertFailure);
            }

            bool isResultIdNotEmpty = !string.IsNullOrEmpty(result.Id);
            bool areImagesNotEmpty = input.Images != null && input.Images.Any();

            if (isResultIdNotEmpty && areImagesNotEmpty)
            {
                if (int.TryParse(result.Id, out int processHistoryId))
                {
                    var files = input.Images
                        .Where(file => !string.IsNullOrEmpty(file))  // Only select non-empty FileId
                        .Select(file => new CreateProcessFileDto { ProcessHistoryId = processHistoryId, FileId = file })
                        .ToList();

                    if (files.Any())  // Only create ProcessFiles if there are any non-empty FileId
                    {
                        await _fileService.CreateProcessFiles(files);
                    }
                }
            }

            // After creating the action, remove the related cache
            await _cacheService.RemoveByPrefixAsync($"{CacheKeysConst.PROCESS_REQUEST_HISTORY}-{input.ProcessId}");
            await _cacheService.RemoveByPrefixAsync($"{CacheKeysConst.PROCESS_HISTORY}-{CacheKeysConst.BY}-{CacheKeysConst.REQUEST}-{input.ReqId}");

            return result;
        }


        public async Task<ResultDto> CreateProcessFiles(List<string> inputs)
        {
            var historyJson = new JsonDto()
            {
                Json = JsonSerializer.Serialize(inputs)
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_FILE_Ins, historyJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("These history images with input: {@CreateProcessHistoryInput} can not create. Error: {@Error}", inputs, result.ErrorDesc);
                return Result.Failure(HistoryErrors.InsertFailure);
            }
            return result;
        }

        #endregion
    }
}