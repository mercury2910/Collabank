using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Requests.Dto;
using Collateral.gAMSPro.Models;
using System.Threading.Tasks;
using Collateral.gAMSPro.Utils;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using System.Linq;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.Collections.Generic;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessHistory;
using Serilog;
using System.Web.WebPages;
using Collateral.gAMSPro.Exceptions;

namespace Collateral.gAMSPro.Requests
{
    public class RequestService : gAMSProCollateralAppServiceBase, IRequestService
    {
        private IRepository<TSDB_REQUEST, int> _requestRepository;
        private readonly IProcessHistoryService _processHistoryService;
        
        #region Public Method

        public RequestService(
            IRepository<TSDB_REQUEST, int> requestRepository,
            IProcessHistoryService processHistoryService
        )
        {
            _requestRepository = requestRepository;
            _processHistoryService = processHistoryService;
        }

        public async Task<RequestEntity> GetRequestEntityById(int id)
        {
            var requestEntity = await _requestRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            var requestDto = ObjectMapper.Map<RequestEntity>(requestEntity);
            return requestDto;
        }

        public async Task<List<GetRequestInfoDto>> GetRequestByReqCode(string reqCode)
        {
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetRequestInfoDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ByReqCode, new
                {
                    ReqCode = reqCode
                });

            return result;
        }

        public async Task<List<GetRequestDto>> GetRequestByProcessIds(List<int> processIds)
        {
            var parameter = new JsonDto()
            {
                Json = System.Text.Json.JsonSerializer.Serialize(processIds)
            };

            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetRequestDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ByProcessIds, parameter);

            return result;
        }

        public async Task<GetRequestDto> GetRequestById(int id)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<GetRequestDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ById, new
                {
                    Id = id
                })).FirstOrDefault(); 

            return result;
        }

        public Task<PagedResultDto<GetProcessHistoryDto>> GetRequestHistory(ProcessHistoryFilterDto input)
        {
            return _processHistoryService.GetProcessHistoryListFilter(input);
        }

        public async Task<PagedResultDto<GetRequestDto>> GetRequestListFilter(GetRequestListFilterDto requestFilter)
        {
            var parameter = new JsonDto { Json = System.Text.Json.JsonSerializer.Serialize(requestFilter) };
            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetRequestDto>(collateralStoreProcedureConsts.TSDB_REQUEST_Search, requestFilter);

            return new PagedResultDto<GetRequestDto>
            {
                TotalCount = (int)(result.Any() ? result.First().TotalCount : 0),
                Items = result
            };
        }

        public async Task<ResultDto> CreateRequest(CreateRequestDto input)
        {
            SetAuditForCreateDto(input);

            var requestJson = new JsonDto { Json = System.Text.Json.JsonSerializer.Serialize(input) };

            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_REQUEST_Ins, requestJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("The request with input: {@CreateRequestInput} can not update. Error: {@Error}", input, result.ErrorDesc);
                return Result.Failure(RequestErrors.InsertFailure);
            }

            return result;
        }

        public async Task<ResultDto> UpdateRequest(UpdateRequestDto input)
        {
            var request = await _requestRepository.GetAsync(input.Id);
            if(request.State != StateConsts.EDIT && !request.State.IsEmpty())
            {
                Log.Information("The request with Id: {@RequestId} can not update.", request.Id);
                return Result.Failure(RequestErrors.UpdateFailure);
            }

            ObjectMapper.Map(input, request);

            if(request.State != StateConsts.EDIT)
            {
                SetAuditForUpdate(request);
            }
            
            await _requestRepository.UpdateAsync(request);

            return Result.Success(request.Id);
        }

        public async Task<ResultDto> ApproveRequest(int id)
        {
            var request = await _requestRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (request.AuthStatus != ApproveStatusConsts.Approve)
            {
                request.AuthStatus = ApproveStatusConsts.Approve;
                request.ApprovalTime = DateTime.Now;
                await _requestRepository.UpdateAsync(request);
            }

            return Result.Success(request.Id);
        }
        #endregion
    }
}
