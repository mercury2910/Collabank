using Abp.Dependency;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.MultiTenancy.Accounting
{
    public interface IInvoiceNumberGenerator : ITransientDependency
    {
        Task<string> GetNewInvoiceNumber();
    }
}