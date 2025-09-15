using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backcore.Context;
using backcore.Models;
using Microsoft.AspNetCore.Authorization;
using backcore.Services.ActionService;
using System.Diagnostics;
using System.ComponentModel;

namespace backcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactusController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ContactusController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<Contactus>> GetContactus()
        {
            if (_context.Contactus == null)
            {
                return NotFound();
            }
            var contactus = await _context.Contactus.FindAsync(1);

            if (contactus == null)
            {
                return NotFound();
            }

            return contactus;
        }

        // POST: api/Contactus
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Contactus>> PostContactus(Contactus contactus)
        {
            if (_context.Contactus == null) return Problem("Entity set 'CouvMediatContext.Contactus'  is null.");

            _context.Contactus.Add(contactus);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetContactus", new { id = contactus.Id }, contactus);
        }
    }
}
