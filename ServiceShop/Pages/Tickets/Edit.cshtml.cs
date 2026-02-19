using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Tickets
{
    public class EditModel : TicketServicePageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public EditModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ticket Ticket { get; set; } = default!;

        

        // GET ________________________________________
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            Ticket =  await _context.Ticket
                .Include(t => t.TicketDatas)
                    .ThenInclude(td => td.Service)
                .FirstOrDefaultAsync(m => m.ID == id);

            
            if (Ticket == null)
            {
                return NotFound();
            }



            PopulateAssignedServiceDataList(_context, Ticket);
            ViewData["DeviceID"] = new SelectList(_context.Device, "ID", "ModelName");

            return Page();
        }

        
        // POST ________________________________________
        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedServices, string action)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketToUpdate = await _context.Ticket
                .Include(t => t.TicketDatas)
                    .ThenInclude(td => td.Service)
                .FirstOrDefaultAsync(t => t.ID == id);

            UpdateTicketServices(_context, selectedServices, ticketToUpdate);



            if (ticketToUpdate == null)
            {
                return NotFound();
            }

            switch (action)
            {
                case "working":
                    ticketToUpdate.Status = "Working On It";
                    break;
                case "ready":
                    ticketToUpdate.Status = "Ready for Pickup";
                    break;
                case "close":
                    ticketToUpdate.Status = "Closed";
                    break;
                default:
                    break;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

       

        private bool TicketExists(int id)
        {
            return _context.Ticket.Any(e => e.ID == id);
        }
    }
}
