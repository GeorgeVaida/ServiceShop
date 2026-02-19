using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Tickets
{
    public class CreateModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public CreateModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }


        // GET _____________________________________________________________
        public IActionResult OnGet()
        {
            ViewData["Devicebag"] = new SelectList(_context.Device, "ID", "SerialNumber");
            return Page();
        }




        [BindProperty]
        public Ticket Ticket { get; set; } = default!;





        // POST _____________________________________________________________
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Ticket.Add(Ticket);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
