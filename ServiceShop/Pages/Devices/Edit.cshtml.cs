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

namespace ServiceShop.Pages.Devices
{
    public class EditModel : PageModel
    {
        private readonly ServiceShop.Data.ServiceShopContext _context;

        public EditModel(ServiceShop.Data.ServiceShopContext context)
        {
            _context = context;
        }



        [BindProperty]
        public Device Device { get; set; } = default!;


        // GET _____________________________________________________________
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var device =  await _context.Device.FirstOrDefaultAsync(m => m.ID == id);
            if (device == null)
            { 
                return NotFound();
            }
            ViewData["Categorybag"] = new SelectList(_context.Category, "ID", "Name", device.CategoryID);


            Device = device;
            return Page();
        }






        // POST _____________________________________________________________
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

           // _context.Attach(Device).State = EntityState.Modified;
           var device = await _context.Device.FirstOrDefaultAsync(d => d.ID == Device.ID);
            device.ModelName = Device.ModelName;
            device.SerialNumber = Device.SerialNumber;
            device.CategoryID = Device.CategoryID;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeviceExists(Device.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool DeviceExists(int id)
        {
            return _context.Device.Any(e => e.ID == id);
        }
    }
}
