using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ServiceShopMobile.Models
{
    public class SelectedServices
    {
        public int ServiceID { get; set; }
        public Service? Service { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsSelected { get; set; }
    }
}
