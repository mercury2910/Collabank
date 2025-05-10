using Abp.Application.Services;
using Common.gAMSPro.Impls.WfDefinitions.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.WfDefinitions
{
    public interface IWfDefinitionAppService : IApplicationService
    {
        Task<IDictionary<string, object>> WF_EXECUTE(WfDefinitionParam param);
    }
}
