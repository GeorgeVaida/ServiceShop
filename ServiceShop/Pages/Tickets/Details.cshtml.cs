using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Tickets
{
    public class DetailsModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public DetailsModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        public Ticket Ticket { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Ticket
                .Include(t => t.TicketDatas)
                    .ThenInclude(td => td.Service)
                .Include(t => t.Device).FirstOrDefaultAsync(m => m.ID == id);

            if (ticket is not null)
            {
                Ticket = ticket;

                return Page();
            }

            return NotFound();
        }
    }
}
