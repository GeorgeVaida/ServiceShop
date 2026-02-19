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
    public class IndexModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public IndexModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }

        public IList<Device> Device { get;set; } = default!;

        public async Task OnGetAsync()
        {
            var userEmail = User.Identity.Name;

            if (User.IsInRole("Admin"))
            {
                Device = await _context.Device.Include(d => d.Category).ToListAsync();
            }
            else
            {
                Device = await _context.Device.Where(d => d.Customer.Email == userEmail).Include(d => d.Category).ToListAsync();
            }
        }
    }
}
