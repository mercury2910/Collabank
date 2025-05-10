using Abp.Application.Services;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Common.gAMSPro.ExecQuery
{
    public interface IExecQueryAppService : IApplicationService
    {
        Task<DataSet> Execute(string queryString);
    }
}
