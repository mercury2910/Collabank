using GSOFTcore.gAMSPro.Dto;

namespace GSOFTcore.gAMSPro.Organizations.Dto
{
    public class FindOrganizationUnitUsersInput : PagedAndFilteredInputDto
    {
        public long OrganizationUnitId { get; set; }
    }
}
