using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ServiceShop.Models
{
    public class AssignedServiceData
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public bool Assigned { get; set; }
    }
}
