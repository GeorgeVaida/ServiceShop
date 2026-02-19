using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceShop.Models
{
    public class Service
    {
        public int ID { get; set; }
        public string Name { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }



        // M:M
        public ICollection<TicketData>? TicketDatas { get; set; }
    }
}
