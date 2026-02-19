using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ServiceShopMobile.Models
{
    public class TicketData
    {
        public int ServiceID { get; set; }
        public Service? Service { get; set; }

        public int TicketID { get; set; }
    }
}
