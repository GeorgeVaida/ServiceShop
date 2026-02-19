using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceShopMobile.Models
{
    public class Ticket
    {
        public int ID { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int DeviceID { get; set; }
        public Device Device { get; set; }

        public List<TicketData> TicketDatas { get; set; } = new List<TicketData>();
    }
}
