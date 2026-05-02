using Microsoft.AspNetCore.Http.HttpResults;
using OrderManagementAPIWITHCoreSIR.DAL;
using OrderManagementAPIWITHCoreSIR.Ebtities;

namespace OrderManagementAPIWITHCoreSIR.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _repo;
        public OrderService(IOrderRepository os)
        {
            _repo = os;
        }

        public async Task<List<OrderMaster>> GetAll()
        {
           var data= await _repo.Get();
            return data;
            

        }
      public async  Task<OrderMaster> GetAllById(int id)
        {
           return await _repo.GetById(id);
        }
      public async  Task<OrderMaster> CreateAsync(OrderMaster master)
        {
          return  await _repo.Create(master);
        }
      public async  Task UpdateAsync(int id, OrderMaster item)
        {
            var data = await _repo.GetById(id);
            if (data == null)
                throw new Exception("Order not Found");
            data.CustomerName=item.CustomerName;
            data.OrderDate=item.OrderDate;
            data.orderDetails = item.orderDetails;
            await _repo.Update(data);

        }
      public async Task DeleteAsync(int id)
        {
            await _repo.Delete(id);
        }
    }
}
