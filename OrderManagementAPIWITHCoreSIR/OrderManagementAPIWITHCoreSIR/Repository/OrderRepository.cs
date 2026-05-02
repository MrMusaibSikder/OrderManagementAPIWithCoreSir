using Microsoft.EntityFrameworkCore;
using OrderManagementAPIWITHCoreSIR.DAL;
using OrderManagementAPIWITHCoreSIR.Ebtities;

namespace OrderManagementAPIWITHCoreSIR.Services
{
    public class OrderRepository:IOrderRepository
    {
        private readonly MyDbContext db;
        public OrderRepository(MyDbContext _db)
        {
            db = _db;
        }

       public async Task<List<OrderMaster>> Get()
        {
            return await db.Masters.Include(c=>c.orderDetails).ToListAsync();
        }
      public async Task<OrderMaster?> GetById(int id)
        {
            return await db.Masters.Include(c=>c.orderDetails).FirstOrDefaultAsync(c=>c.Id==id);
        }
       public async Task<OrderMaster> Create(OrderMaster master)
        {
           await db.Masters.AddAsync(master);
            await db.SaveChangesAsync();
            return master;

        }
      public async  Task Update( OrderMaster item)
        {
             db.Update(item);
            await db.SaveChangesAsync();
           
        }
       public async Task Delete(int id)
        {
            var data = await db.Masters.Include(c=>c.orderDetails).FirstOrDefaultAsync(c=>c.Id==id);
            if (data!= null)
            {
                db.Details.RemoveRange(data.orderDetails);
                db.Masters.Remove(data);
                await db.SaveChangesAsync();
            }
        }

    }
}
