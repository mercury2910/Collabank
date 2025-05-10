using Abp.EntityHistory;
using GSOFTcore.gAMSPro.Authorization.Users;

namespace GSOFTcore.gAMSPro.Auditing
{
    /// <summary>
    /// A helper class to store an <see cref="EntityChange"/> and a <see cref="User"/> object.
    /// </summary>
    public class EntityChangeAndUser
    {
        public EntityChange EntityChange { get; set; }

        public User User { get; set; }
    }
}