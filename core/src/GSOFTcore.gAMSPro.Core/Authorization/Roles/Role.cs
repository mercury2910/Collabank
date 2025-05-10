using Abp.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users;
using System;

namespace GSOFTcore.gAMSPro.Authorization.Roles
{
    /// <summary>
    /// Represents a role in the system.
    /// </summary>
    public class Role : AbpRole<User>
    {
        //Can add application specific role properties here

        //HungDV - 14/05/2019 - Added fields to sync UAM

        //public virtual string UamApplicationCode { get; set; }

        //public virtual string UamRoleCode { get; set; }

        //public virtual Guid? UamWfDataId { get; set; }


        public Role()
        {

        }

        public Role(int? tenantId, string displayName)
            : base(tenantId, displayName)
        {

        }

        public Role(int? tenantId, string name, string displayName)
            : base(tenantId, name, displayName)
        {

        }
    }
}
