using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OrderManagementAPIWITHCoreSIR.Ebtities
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        
        public string? ProductionName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        //[ForeignKey("OrderMaster")]
        public int OrderMasterId { get; set; }
        [JsonIgnore]
        public OrderMaster? orderMaster { get; set; }


    }
}
