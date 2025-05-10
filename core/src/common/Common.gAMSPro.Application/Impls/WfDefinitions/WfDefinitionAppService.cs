using Abp.Application.Services;
using Abp.Authorization;
using Common.gAMSPro.Impls.WfDefinitions.Dto;
using Common.gAMSPro.Intfs.WfDefinitions;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.WfDefinitions
{
	[AbpAuthorize]
    public class WfDefinitionAppService : IWfDefinitionAppService
    {
        IStoreProcedureProvider storeProcedureProvider;

        public WfDefinitionAppService(IStoreProcedureProvider storeProcedureProvider)
        {
            this.storeProcedureProvider = storeProcedureProvider;
        }
            [AbpAuthorize(AppPermissions.Pages_Administration_WF_EXECUTE)]

        public async Task<IDictionary<string, object>> WF_EXECUTE(WfDefinitionParam param)
        {
            return await this.storeProcedureProvider.GetResultValueFromStore("WF_EXECUTE", param);
        }
    }
}
