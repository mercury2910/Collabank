using Core.gAMSPro;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data;
using GSOFTcore.gAMSPro.Helpers;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Authorization;

namespace Common.gAMSPro.ExecQuery
{
    public class ExecQueryAppService : gAMSProCoreAppServiceBase, IExecQueryAppService
    {
        public ExecQueryAppService()
        {
        }
        //[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ExecQuery, gAMSProCorePermissions.Action.Approve)]

        public async Task<DataSet> Execute(string queryString)
        {
            if (string.IsNullOrEmpty(queryString))
                queryString = "";
            string storeName = "CM_BRANCH_GET_ALL_HD";
            ReportParameter reportParameter = new ReportParameter();
            reportParameter.Name = "l_QUERY";
            reportParameter.Value = queryString;
            List<ReportParameter> reports = new List<ReportParameter>();
            reports.Add(reportParameter);
            var temp = (await storeProcedureProvider
                .GetMultiDataFromStoredProcedure(storeName, reports));
            return temp;
        }
    }
}
