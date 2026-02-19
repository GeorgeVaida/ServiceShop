using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceShopMobile.Models
{
    public class Device
    {
        public int ID { get; set; }
        public string ModelName { get; set; }
        public string SerialNumber { get; set; }



        public int CategoryID { get; set; }
        public Category? Category { get; set; }

        public int CustomerID { get; set; }
        
    }
}
