using GSOFTcore.gAMSPro.Chat.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Chat.Exporting
{
    public interface IChatMessageListExcelExporter
    {
        FileDto ExportToFile(List<ChatMessageExportDto> messages);
    }
}
