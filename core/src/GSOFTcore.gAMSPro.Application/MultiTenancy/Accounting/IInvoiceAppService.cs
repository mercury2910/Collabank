using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.MultiTenancy.Accounting.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.MultiTenancy.Accounting
{
    public interface IInvoiceAppService
    {
        Task<InvoiceDto> GetInvoiceInfo(EntityDto<long> input);

        Task CreateInvoice(CreateInvoiceDto input);
    }
}
