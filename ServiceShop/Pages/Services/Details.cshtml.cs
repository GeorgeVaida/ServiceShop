using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Pages.Services
{
    public class DetailsModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public DetailsModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        public Service Service { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Service.FirstOrDefaultAsync(m => m.ID == id);

            if (service is not null)
            {
                Service = service;

                return Page();
            }

            return NotFound();
        }
    }
}
