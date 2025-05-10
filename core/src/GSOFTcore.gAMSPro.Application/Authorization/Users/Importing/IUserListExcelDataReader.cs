using Abp.Dependency;
using GSOFTcore.gAMSPro.Authorization.Users.Importing.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Authorization.Users.Importing
{
    public interface IUserListExcelDataReader : ITransientDependency
    {
        List<ImportUserDto> GetUsersFromExcel(byte[] fileBytes);
    }
}
