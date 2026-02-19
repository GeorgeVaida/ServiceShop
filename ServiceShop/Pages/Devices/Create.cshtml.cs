using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Devices
{
    public class CreateModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public CreateModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }


        // GET ________________

        public IActionResult OnGet()
        {
            var categories = _context.Category.ToList();
            var customers = _context.Customer.ToList();

            ViewData["CategoryId"] = new SelectList(categories, "ID", "Name");
            ViewData["CustomerId"] = new SelectList(customers, "ID", "Name");

            return Page();
        }

        [BindProperty]
        public Device Device { get; set; } = default!;






        // POST ________________________
        public async Task<IActionResult> OnPostAsync()
        {

            if (!ModelState.IsValid)
            {
                return Page();
            }



            _context.Device.Add(Device);
            await _context.SaveChangesAsync();




            return RedirectToPage("./Index");
        }
    }
}
