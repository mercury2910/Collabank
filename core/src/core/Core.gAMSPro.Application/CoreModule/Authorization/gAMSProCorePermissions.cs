namespace Common.gAMSPro.Core.Authorization
{
    /// <summary>
    /// Defines string constants for application's permission names.
    /// <see cref="AppAuthorizationProvider"/> for permission definitions.
    /// </summary>
    public static class gAMSProCorePermissions
    {
        public const string Pages = "gAMSProCorePermissions.Pages";
        public class Prefix
        {
            public const string Administration = "Pages.Administration";
        }
        public class Page
        {
            public const string Branch = "Branch";
            public const string Menu = "Menu";
            public const string Department = "Department";
            public const string Region = "Region";
            public const string DeptGroup = "DeptGroup";
            public const string SupplierType = "SupplierType";
            public const string Supplier = "Supplier";
            public const string GoodsType = "GoodsType";
            public const string GoodsTypeReal = "GoodsTypeReal";
            public const string Unit = "Unit";
            public const string Goods = "Goods";
            public const string Division = "Division";
            public const string Employee = "Employee";
            public const string InsuCompany = "InsuCompany";
            public const string Model = "Model";
            public const string CarType = "CarType";
            public const string AllCode = "AllCode";
            public const string SysParameters = "SysParameter";
            public const string Workflow = "Workflow";
            public const string ReportTemplate = "ReportTemplate";
            public const string TlUser = "TlUser";
            public const string AccountKT = "AccountKT";
            public const string SecurInfo = "SecurInfo";
            public const string CommonTerm = "CommonTerm";
            public const string ExecQuery = "ExecQuery";
            public const string Settings = "Settings";
            public const string Maintenance = "Maintenance";
            public const string AuditLogs = "AuditLogs";
            public const string RequestType = "RequestType";
            public const string Request = "Request";
            public const string Status = "Status";
            public const string Location = "Location";
            public const string Cluster = "Cluster";
            public const string ProcessStep = "ProcessStep";
            public const string Action = "Action";
            public const string Reason = "Reason";
            public const string Hangfire = "Hangfire";
            public const string TimeOff = "TimeOff";
        }
        public class Action
        {
            public const string Create = "Create";
            public const string Edit = "Edit";
            public const string Update = "Update";
            public const string Delete = "Delete";
            public const string View = "View";
            public const string Approve = "Approve";
            public const string Search = "Search";
            public const string Access = "Access";
            public const string Reject = "Reject";
            public const string ApproveKSS = "ApproveKSS";
            public const string AccessStorekeepers = "AccessStorekeepers";
            public const string ApproveDeputy = "ApproveDeputy";
            public const string ApproveKhoi = "ApproveKhoi";
            public const string FinishCheck = "FinishCheck";
            public const string PerformAction = "PerformAction";
        }
    }
}