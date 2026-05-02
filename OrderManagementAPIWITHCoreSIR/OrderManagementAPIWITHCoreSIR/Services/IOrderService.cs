using OrderManagementAPIWITHCoreSIR.Ebtities;

namespace OrderManagementAPIWITHCoreSIR.Services
{
    public interface IOrderService
    {
        Task<List<OrderMaster>> GetAll();
        Task<OrderMaster> GetAllById(int id);
        Task<OrderMaster> CreateAsync(OrderMaster master);
        Task UpdateAsync(int id,OrderMaster item);
        Task DeleteAsync(int id);
    }
}
