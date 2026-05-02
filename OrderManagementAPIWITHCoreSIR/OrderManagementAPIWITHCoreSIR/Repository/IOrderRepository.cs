using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using OrderManagementAPIWITHCoreSIR.Ebtities;

namespace OrderManagementAPIWITHCoreSIR.Services
{
    public interface IOrderRepository
    {
        Task <List<OrderMaster>> Get ();
        Task<OrderMaster> GetById (int id);
        Task<OrderMaster> Create (OrderMaster master);
        Task Update(OrderMaster item);
        Task Delete(int id);
    }
}
