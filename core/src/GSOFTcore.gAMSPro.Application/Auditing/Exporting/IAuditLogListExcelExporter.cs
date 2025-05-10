using GSOFTcore.gAMSPro.Auditing.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Auditing.Exporting
{
    public interface IAuditLogListExcelExporter
    {
        FileDto ExportToFile(List<AuditLogListDto> auditLogListDtos);

        FileDto ExportToFile(List<EntityChangeListDto> entityChangeListDtos);
    }
}
