using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Configuration;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.MLModel.Dto;
using Collateral.gAMSPro.MLModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.CoreModule.Utils;
using Collateral.gAMSPro.Locations;
using Collateral.gAMSPro.Employees;
using Serilog;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Employee;

namespace Collateral.gAMSPro.MLModel
{
    public class MLModelService : gAMSProCollateralAppServiceBase, IMLModelService
    {
        private readonly IConfigurationRoot _appConfiguration;
        private readonly ICacheService _cacheService;
        private readonly ILocationService _locationService;
        private readonly IEmployeeService _employeeService;
        private readonly RestClient _client;

        public MLModelService(
            IHostingEnvironment env,
            ICacheService cacheService,
            ILocationService locationService,
            IEmployeeService employeeService
        )
        {
            _appConfiguration = env.GetAppConfiguration();
            _cacheService = cacheService;
            _locationService = locationService;
            _employeeService = employeeService;

            string basePath = _appConfiguration[CollateralConsts.MLServer_BASE_PATH];
            _client = new RestClient(basePath);
        }

        #region Public Method
        public async Task<List<PredictRequestDto>> GetTotalRequest(PredictRequestFilter filter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetPredictedRequestsKey(JsonSerializer.Serialize(filter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<PredictRequestDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var allMonths = Enumerable.Range(1, 12).ToList();
                var totalRequests = await storeProcedureProvider.GetDataFromStoredProcedure<TotalRequestDto>(collateralStoreProcedureConsts.TSDB_REQUEST_AfterMonth, filter);
                var currentMonths = totalRequests.Select(request => request.Month).ToList();

                // Find the largest month in currentMonths
                int maxCurrentMonth = currentMonths.Any() ? currentMonths.Max() : 0;
                // Months to predict are those after the largest current month
                var predictMonths = allMonths.Where(month => month > maxCurrentMonth).ToList();

                // Create PredictRequestDto for months before the max current month with NumsRequest = 0
                var resultBeforeMaxMonth = allMonths
                    .Where(month => month <= maxCurrentMonth && !currentMonths.Contains(month))
                    .Select(month => new PredictRequestDto
                    {
                        Month = month,
                        Year = filter.Year,
                        NumsRequest = 0,
                        ClusterId = filter.ClusterId,
                        IsPredicted = false
                    }).ToList();

                // Map the actual total requests
                var resultFromRequests = totalRequests.Select(request => new PredictRequestDto
                {
                    Month = request.Month,
                    Year = filter.Year,
                    NumsRequest = request.NumsRequest,
                    ClusterId = filter.ClusterId,
                    IsPredicted = false
                }).ToList();

                // Combine results from actual requests and generated for months before max month
                result = resultBeforeMaxMonth.Concat(resultFromRequests).ToList();

                if (predictMonths.Any())
                {
                    var predictions = await GetPredictRequest(new MLRequestRequest
                    {
                        ClusterId = filter.ClusterId,
                        ReqTypeId = filter.ReqTypeId,
                        Year = filter.Year,
                        Months = predictMonths,
                    });

                    var predictedRequests = predictions.Select(prediction => new PredictRequestDto
                    {
                        Month = prediction.Key,
                        Year = filter.Year,
                        NumsRequest = prediction.Value,
                        ClusterId = filter.ClusterId,
                        IsPredicted = true
                    });

                    result.AddRange(predictedRequests);
                }
                // Sort the result by month
                result = result.OrderBy(r => r.Month).ToList();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result;
        }

        public async Task<PagedResultDto<LocationEntity>> GetSuggestionLocation(SuggestLocationFilter filter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetSuggestLocationsKey(JsonSerializer.Serialize(filter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<LocationEntity>>(cacheKey);

            if (result == null)
            {
                var locationRequests = await storeProcedureProvider.GetDataFromStoredProcedure<SuggestLocationDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ForSuggestionLocation, filter);

                if (!locationRequests.Any())
                    return new PagedResultDto<LocationEntity>();

                var input = locationRequests.Select(locationRequest => new MLLocationRequest
                {
                    LocationId = locationRequest.LocationId,
                    RequestExec = locationRequest.RequestExec,
                    CompletedRequest = locationRequest.CompletedRequest,
                    CompletedReqType = locationRequest.CompletedReqType,
                    Distance = UtilsFunctions.CalculateDistance(locationRequest.LocationCordinates, locationRequest.UnitCordinates),
                    AvgTime = locationRequest.AvgTime
                }).ToList();

                var maxRequestExec = input.Max(locationRequest => locationRequest.RequestExec);

                var locations = await _locationService.GetAllLocation();
                var responses = await GetSuggestionLocation(input);

                var suggestLocations = locations
                    .Join(responses,
                          entity => entity.Id,
                          response => response.LocationId,
                          (entity, response) => new { LocationEntity = entity, response.Score })
                    .Join(input,
                            combined => combined.LocationEntity.Id,
                            inputItem => inputItem.LocationId,
                            (combined, inputItem) => new
                            {
                                combined.LocationEntity,
                                Score = combined.Score + (maxRequestExec - inputItem.RequestExec) * 0.01,
                            }
                    )
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();

                result = new PagedResultDto<LocationEntity>
                {
                    TotalCount = 1,
                    Items = new List<LocationEntity> { suggestLocations.LocationEntity }
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        #endregion
        public async Task<PagedResultDto<EmployeeEntity>> GetSuggestionEmployee(SuggestEmployeeFilter filter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetSuggestEmployeesKey(JsonSerializer.Serialize(filter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<EmployeeEntity>>(cacheKey);

            if (result == null)
            {
                var employeeRequests = await storeProcedureProvider.GetDataFromStoredProcedure<SuggestEmployeeDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ForSuggestionEmployee, filter);

                if (!employeeRequests.Any())
                    return new PagedResultDto<EmployeeEntity>();

                var input = employeeRequests.Select(employeeRequest => new MLEmployeeRequest
                {
                    EmployeeId = employeeRequest.EmployeeId,
                    RequestExec = employeeRequest.RequestExec,
                    CompletedRequest = employeeRequest.CompletedRequest,
                    CompletedReqType = employeeRequest.CompletedReqType,
                    AvgTime = employeeRequest.AvgTime
                }).ToList();

                // Tính max RequestExec
                var maxRequestExec = input.Max(employeeRequest => employeeRequest.RequestExec);

                var employees = await _employeeService.GetAllEmployee();
                var responses = await GetSuggestionEmployee(input);

                var suggestEmployees = employees
                    .Join(responses,
                          entity => entity.Id,
                          response => response.EmployeeId,
                          (entity, response) => new { EmployeeEntity = entity, response.Score })
                    .Join(input,
                            combined => combined.EmployeeEntity.Id,
                            inputItem => inputItem.EmployeeId,
                            (combined, inputItem) => new
                            {
                                combined.EmployeeEntity,
                                Score = combined.Score + (maxRequestExec - inputItem.RequestExec) * 0.3,
                            }
                    )
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();

                if (suggestEmployees == null)
                {
                    return new PagedResultDto<EmployeeEntity>();
                }

                result = new PagedResultDto<EmployeeEntity>
                {
                    TotalCount = 1,
                    Items = new List<EmployeeEntity> { suggestEmployees.EmployeeEntity }
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }
        #region Private Method
        public async Task<Dictionary<int, int>> GetPredictRequest(MLRequestRequest input)
        {
            var request = new RestRequest("predict/request", Method.POST);
            request.AddJsonBody(input); // Adding the input as the request body

            var response = await _client.ExecuteAsync<MLRequestResponse>(request);

            if (response.IsSuccessful)
            {
                return response.Data.TotalRequest;
            }
            else
            {
                return new Dictionary<int, int>();
            }
        }

        public async Task<List<MLLocationResponse>> GetSuggestionLocation(List<MLLocationRequest> inputs)
        {
            var request = new RestRequest("suggest/location", Method.POST);
            request.AddJsonBody(inputs); // Adding the input as the request body

            var response = await _client.ExecuteAsync<List<MLLocationResponse>>(request);

            if (response.IsSuccessful)
            {
                return response.Data;
            }
            else
            {
                return new List<MLLocationResponse>();
            }
        }
        public async Task<List<MLEmployeeResponse>> GetSuggestionEmployee(List<MLEmployeeRequest> inputs)
        {
            var request = new RestRequest("suggest/employee", Method.POST);
            request.AddJsonBody(inputs); // Adding the input as the request body

            var response = await _client.ExecuteAsync<List<MLEmployeeResponse>>(request);

            if (response.IsSuccessful)
            {
                return response.Data;
            }
            else
            {
                return new List<MLEmployeeResponse>();
            }
        }
        #endregion
    }
}
