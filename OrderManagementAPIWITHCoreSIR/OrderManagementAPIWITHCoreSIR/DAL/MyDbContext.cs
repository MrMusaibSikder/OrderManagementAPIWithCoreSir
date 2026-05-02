using Microsoft.EntityFrameworkCore;
using OrderManagementAPIWITHCoreSIR.Ebtities;

namespace OrderManagementAPIWITHCoreSIR.DAL
{
    public class MyDbContext:DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<OrderMaster> Masters { get; set; }
        public DbSet<OrderDetail > Details { get; set; }
    }
}
