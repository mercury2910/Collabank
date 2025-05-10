using GSOFTcore.gAMSPro.Dto;

namespace GSOFTcore.gAMSPro.Common.Dto
{
    public class FindUsersInput : PagedAndFilteredInputDto
    {
        public int? TenantId { get; set; }
    }
}