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
    public class IndexModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public IndexModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        public IList<Ticket> Ticket { get;set; } = default!;



        public async Task OnGetAsync()
        {
            var userEmail = User.Identity.Name;

            if (User.IsInRole("Admin"))
            {
                Ticket = await _context.Ticket.Include(t => t.Device).ToListAsync();
            }
            else
            {
                Ticket = await _context.Ticket
                    .Include(t => t.Device)
                        .Where(d => d.Device.Customer.Email == userEmail)
                    .ToListAsync();
            }
        }
        
     
    }
}
