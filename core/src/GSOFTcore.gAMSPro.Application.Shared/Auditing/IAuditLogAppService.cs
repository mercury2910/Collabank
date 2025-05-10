using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Auditing.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Auditing
{
    public interface IAuditLogAppService : IApplicationService
    {
        Task<PagedResultDto<AuditLogListDto>> GetAuditLogs(GetAuditLogsInput input);

        Task<FileDto> GetAuditLogsToExcel(GetAuditLogsInput input);

        Task<PagedResultDto<EntityChangeListDto>> GetEntityChanges(GetEntityChangeInput input);

        Task<PagedResultDto<EntityChangeListDto>> GetEntityTypeChanges(GetEntityTypeChangeInput input);

        Task<FileDto> GetEntityChangesToExcel(GetEntityChangeInput input);

        Task<List<EntityPropertyChangeDto>> GetEntityPropertyChanges(long entityChangeId);

        List<NameValueDto> GetEntityHistoryObjectTypes();


        void RessetPermission();
    }
}