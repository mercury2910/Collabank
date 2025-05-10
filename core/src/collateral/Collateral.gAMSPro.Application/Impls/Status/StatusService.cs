using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Domain.Entities;
using Collateral.gAMSPro.Status.Dto;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using System;
using Collateral.gAMSPro.Consts;
using System.Text.Json;

namespace Collateral.gAMSPro.Status
{
    public class StatusService : gAMSProCollateralAppServiceBase, IStatusService
    {
        private IRepository<TSDB_STATUS, int> _statusRepository;

        public StatusService(IRepository<TSDB_STATUS, int> statusRepository)
        {
            _statusRepository = statusRepository;
        }

        #region Public Method

        public async Task<StatusEntity> GetStatusById(int id)
        {
            var statusEntity = await _statusRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            var statusDto = ObjectMapper.Map<StatusEntity>(statusEntity);
            return statusDto;
        }

        public async Task<List<string>> GetStatusNameList()
        {
            // Take all record that have been active and auth
            var statusNames = await _statusRepository
                .GetAll()
                .AsNoTracking()
                .Where(r => r.RecordStatus == "1" && r.AuthStatus == "A")
                .Select(r => r.StatusName)
                .ToListAsync();
            return statusNames;
        }

        public async Task<PagedResultDto<StatusEntity>> GetStatusListFilter(StatusListFilterDto statusFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(statusFilter);
            Logger.Debug(filter);

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<StatusEntity>(collateralStoreProcedureConsts.TSDB_STATUS_Search, statusFilter);

            return new PagedResultDto<StatusEntity>
            {
                TotalCount = result.Any() ? result.First().TotalCount : 0,
                Items = result
            };
        }

        public async Task<ResultDto> CreateStatus(CreateStatusDto input)
        {
            var mappedStatus = ObjectMapper.Map<TSDB_STATUS>(input);

            SetAuditForCreate(mappedStatus);

            var newStatusId = await _statusRepository.InsertAndGetIdAsync(mappedStatus);

            return new ResultDto()
            {
                Id = newStatusId.ToString()
            };
        }

        public async Task<ResultDto> UpdateStatus(UpdateStatusDto input)
        {
            var status = await _statusRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}"); ;

            ObjectMapper.Map(input, status);

            SetAuditForUpdate(status);
            await _statusRepository.UpdateAsync(status);

            return new ResultDto()
            {
                Id = status.Id.ToString()
            };
        }

        public async Task<ResultDto> DeleteStatusById(int id)
        {
            var status = await _statusRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(status);

            await _statusRepository.DeleteAsync(status);

            return new ResultDto()
            {
                Result = status.RecordStatus
            };
        }

        public async Task<ResultDto> ApproveStatus(int id)
        {
            var status = await _statusRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (status.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(status);
                await _statusRepository.UpdateAsync(status);
            }

            return new ResultDto()
            {
                Id = status.Id.ToString()
            };
        }

        #endregion
    }
}
