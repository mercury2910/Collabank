using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Authorization.Users.Exporting
{
    public interface IUserListExcelExporter
    {
        FileDto ExportToFile(List<UserListDto> userListDtos);
    }
}