using GSOFTcore.gAMSPro.Dto;

namespace GSOFTcore.gAMSPro.Organizations.Dto
{
    public class FindOrganizationUnitRolesInput : PagedAndFilteredInputDto
    {
        public long OrganizationUnitId { get; set; }
    }
}