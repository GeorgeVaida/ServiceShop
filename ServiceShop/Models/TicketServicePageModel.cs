using Microsoft.AspNetCore.Mvc.RazorPages;
using ServiceShop.Data;

namespace ServiceShop.Models
{
    public class TicketServicePageModel : PageModel
    {
        public List<AssignedServiceData> AssignedServiceDataList { get; set; } = new List<AssignedServiceData>();

        public void PopulateAssignedServiceDataList(ServiceShopContext context, Ticket ticket)
        {
            var allServices = context.Service;
            var ticketServices = new HashSet<int>(ticket.TicketDatas.Select(td => td.ServiceID));

            AssignedServiceDataList = new List<AssignedServiceData>();

            foreach(var service in allServices)
            {
                AssignedServiceDataList.Add(new AssignedServiceData
                {
                    ServiceID = service.ID,
                    ServiceName = service.Name,
                    Assigned = ticketServices.Contains(service.ID)
                });
            }
        }

        public void UpdateTicketServices(ServiceShopContext context, string[] selectedServiceIDs, Ticket ticket)
        {
            if (selectedServiceIDs == null)
            {
                ticket.TicketDatas = new List<TicketData>();
                return;
            }

            var selectedServiceIDSet = new HashSet<string>(selectedServiceIDs);
            var ticketServiceIDSet = new HashSet<int>(ticket.TicketDatas.Select(td => td.ServiceID));

            foreach (var service in context.Service)
            {
                if (selectedServiceIDSet.Contains(service.ID.ToString()))
                {

                    if (!ticketServiceIDSet.Contains(service.ID))
                    {
                        ticket.TicketDatas.Add(new TicketData { TicketID = ticket.ID, ServiceID = service.ID });
                    }
                }
                else
                {

                    if (ticketServiceIDSet.Contains(service.ID))
                    {
                        var ticketDataToRemove = ticket.TicketDatas.FirstOrDefault(td => td.ServiceID == service.ID);
                        
                        if (ticketDataToRemove != null)
                        {
                            context.Remove(ticketDataToRemove);
                        }
                    }
                }
            }
        }
    }
}
