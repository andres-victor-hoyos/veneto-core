using System.Collections.Generic;
using System.Threading.Tasks;
using VenetoDigital.Fiscal.Entities;

namespace VenetoDigital.UI.Fiscal.Services
{
    public interface IInvoiceService
    {
        Task<InvoiceResponse> CreateInvoice(Invoice invoice);
        List<Config> GetAllConfigs();
        bool UpdateConfig(IList<Config> configs);
    }
}