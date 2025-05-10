using Abp.Runtime.Validation;

namespace GSOFTcore.gAMSPro.Authorization.Users.Dto
{
    public class GetUsersToExcelInput : IShouldNormalize, IGetUsersInput
    {
        public string Filter { get; set; }

        public string Permission { get; set; }

        public int? Role { get; set; }

        public bool OnlyLockedUsers { get; set; }

        public string Sorting { get; set; }

        public string UserName { get; set; }

        public string AUTH_STATUS { get; set; }

        public string SubbrId { get; set; }
        public string DepId { get; set; }

        public bool IndependentUnit { get; set; }

        public void Normalize()
        {
            if (string.IsNullOrEmpty(Sorting))
            {
                Sorting = "Name,Surname";
            }
        }
    }
}
