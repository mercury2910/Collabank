using GSOFTcore.gAMSPro.Authorization.Users.Importing.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Authorization.Users.Importing
{
    public interface IInvalidUserExporter
    {
        FileDto ExportToFile(List<ImportUserDto> userListDtos);
    }
}
