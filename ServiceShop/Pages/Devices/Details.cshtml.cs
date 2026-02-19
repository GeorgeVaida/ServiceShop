using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Devices
{
    public class DetailsModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public DetailsModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        public Device Device { get; set; } = default!;


        // GET ____________________
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var device = await _context.Device
                .Include(d => d.Category)
                .Include(d => d.Customer)
                .FirstOrDefaultAsync(m => m.ID == id);


            if (device is not null)
            {
                Device = device;

                return Page();
            }

            return NotFound();
        }
    }
}
