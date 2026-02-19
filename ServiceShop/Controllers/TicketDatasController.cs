using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceShop.Data;
using ServiceShop.Models;

namespace ServiceShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketDatasController : ControllerBase
    {
        private readonly ServiceShopContext _context;

        public TicketDatasController(ServiceShopContext context)
        {
            _context = context;
        }

        // GET: api/TicketDatas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketData>>> GetTicketData()
        {
            return await _context.TicketData.ToListAsync();
        }

        // GET: api/TicketDatas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketData>> GetTicketData(int id)
        {
            var ticketData = await _context.TicketData.FindAsync(id);

            if (ticketData == null)
            {
                return NotFound();
            }

            return ticketData;
        }

        // PUT: api/TicketDatas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTicketData(int id, TicketData ticketData)
        {
            if (id != ticketData.ServiceID)
            {
                return BadRequest();
            }

            _context.Entry(ticketData).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketDataExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/TicketDatas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TicketData>> PostTicketData(TicketData ticketData)
        {
            _context.TicketData.Add(ticketData);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (TicketDataExists(ticketData.ServiceID))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetTicketData", new { id = ticketData.ServiceID }, ticketData);
        }

        // DELETE: api/TicketDatas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicketData(int id)
        {
            var ticketData = await _context.TicketData.FindAsync(id);
            if (ticketData == null)
            {
                return NotFound();
            }

            _context.TicketData.Remove(ticketData);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TicketDataExists(int id)
        {
            return _context.TicketData.Any(e => e.ServiceID == id);
        }
    }
}
