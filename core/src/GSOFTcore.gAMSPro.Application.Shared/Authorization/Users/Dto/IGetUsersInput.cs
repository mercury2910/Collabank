using Abp.Application.Services.Dto;

namespace GSOFTcore.gAMSPro.Authorization.Users.Dto
{
    public interface IGetUsersInput : ISortedResultRequest
    {
        string Filter { get; set; }

        string Permission { get; set; }

        int? Role { get; set; }

        bool OnlyLockedUsers { get; set; }

        string UserName { get; set; }

        string AUTH_STATUS { get; set; }

        string SubbrId { get; set; }

        bool IndependentUnit { get; set; }
        string DepId { get; set; }
    }
}