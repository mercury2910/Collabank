using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class LocationErrors
    {
        public static readonly Error GetFailure = new("Locations.GetFailure", "Can't get location.");
        public static readonly Error InsertFailure = new("Locations.InsertFailure", "Can't create location.");
        public static readonly Error UpdateFailure = new("Locations.UpdateFailure", "Can't update location.");
        public static readonly Error DeleteFailure = new("Locations.DeleteFailure", "Can't delete location.");
        public static readonly Error ApproveFailure = new("Locations.ApproveFailure", "Can't approve location.");
        public static readonly Error NotExist = new("Locations.NotExist", "This location is not exist.");
    }
}
