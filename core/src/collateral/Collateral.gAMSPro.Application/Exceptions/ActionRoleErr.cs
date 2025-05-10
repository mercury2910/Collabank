using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ActionRoleErrors
    {
        public static readonly Error InsertFailure = new("ActionRoles.InsertFailure", "Can't create action for this role");
        public static readonly Error UpdateFailure = new("ActionRoles.UpdateFailure", "Can't update action for this role");
        public static readonly Error DeleteFailure = new("ActionRoles.DeleteFailure", "Can't delete action for this role");
    }
}
