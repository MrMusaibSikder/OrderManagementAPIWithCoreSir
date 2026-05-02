using System.ComponentModel.DataAnnotations;

namespace OrderManagementAPIWITHCoreSIR.Ebtities
{
    public class OrderMaster
    {
        [Key]
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }= DateTime.Now;
        public ICollection<OrderDetail> orderDetails { get; set; }
    }
}
