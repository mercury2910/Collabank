using Abp.Authorization.Users;
using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Authorization.Users.Profile.Dto
{
    public class CurrentUserProfileEditDto
    {
        public long Id { get; set; }
        [Required]
        [StringLength(AbpUserBase.MaxNameLength)]
        public string Name { get; set; }

        [StringLength(AbpUserBase.MaxSurnameLength)]
        public string Surname { get; set; }

        [Required]
        [StringLength(AbpUserBase.MaxUserNameLength)]
        public string UserName { get; set; }

        [Required]
        [StringLength(AbpUserBase.MaxEmailAddressLength)]
        public string EmailAddress { get; set; }

        [StringLength(UserConsts.MaxPhoneNumberLength)]
        public string PhoneNumber { get; set; }

        public virtual bool IsPhoneNumberConfirmed { get; set; }

        public string Timezone { get; set; }

        public string QrCodeSetupImageUrl { get; set; }

        public bool IsGoogleAuthenticatorEnabled { get; set; }

        public bool IsTwoFactorEnabled { get; set; }

        public string SubbrId { get; set; }

        public string DEP_ID { get; set; }


        public List<UserListRoleDto> Roles { get; set; }
        public string UserCurrentLanguage { get; set; }
        public string type { get; set; }
    }
}