using Abp.Collections.Extensions;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using GSOFTcore.gAMSPro.DataExporting.Excel.EpPlus;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Storage;
using System.Collections.Generic;
using System.Linq;

namespace GSOFTcore.gAMSPro.Authorization.Users.Exporting
{
    public class UserListExcelExporter : EpPlusExcelExporterBase, IUserListExcelExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public UserListExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<UserListDto> userListDtos)
        {
            return CreateExcelPackage(
                "UserList.xlsx",
                excelPackage =>
                {
                    var sheet = excelPackage.Workbook.Worksheets.Add(L("Users"));
                    sheet.OutLineApplyStyle = true;

                    var no = 1;

                    AddHeader(
                        sheet,
                        L("No"),
                        L("UserName"),
                        L("Name"),
                        L("SubbrId"),
                        L("DepId"),
                        L("Roles"),
                        L("EmailAddress"),
                        L("EmailConfirm"),
                        L("ActiveStatus"),
                        L("CreationTime"),
                        L("AuthStatus")
                        );

                    AddObjects(
                        sheet, 2, userListDtos,
                        _ => no++,
                        _ => _.UserName,
                        _ => _.Name,
                        _ => _.SubbrName,
                        _ => _.DeptName,
                        _ => _.Roles.Select(r => r.RoleName).JoinAsString(", "),
                        _ => _.EmailAddress,
                        _ => _.IsEmailConfirmed ? L("ActiveEmail") : L("InActiveEmail"),
                        _ => _.IsActive ? L("Activatie") : L("InActivatie"),
                        _ => _.CreationTime.ToString("dd/MM/yyyy"),
                        _ => _.AuthStatusName
                        );

                    //Formatting cells

                    var creationTimeColumn = sheet.Column(9);

                    for (var i = 1; i <= 9; i++)
                    {
                        sheet.Column(i).AutoFit();
                    }
                });
        }
    }
}
