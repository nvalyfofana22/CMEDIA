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
using Microsoft.AspNetCore.Mvc.RazorPages;
using backcore.Services.ActionService;

namespace backcore.Controllers
{
    public class ServiceResponse
    {
        public List<Service> Datas { get; set; } = new List<Service>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class ServiceController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ServiceController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetAllServices()
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            return await _context.Services.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        [HttpGet("isDefault")]
        public async Task<ActionResult<IEnumerable<Service>>> GetDefaultServices()
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services' is null.");

            return await _context.Services.Where(_ => _.IsDefault == true).Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        [HttpGet("isPicture")]
        public async Task<ActionResult<IEnumerable<Service>>> GetPictureServices()
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services' is null.");

            return await _context.Services.Where(_ => _.IsPicture == true).Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Service
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Service>>> GetServices(int page, float perPage, string? name = "")
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            double count = 0;
            List<Service> items = new List<Service>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Services.Count() / perPage);
                items = await _context.Services
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Services.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Services
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Services.Count() / perPage);
            var items = await _context.Services
                .Where(_ => _.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync();*/

            var response = new ServiceResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Services.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Service/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Service>> GetService(int id)
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            return service;
        }

        // PUT: api/Service/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutService(int id, Service service)
        {
            if (id != service.Id) return BadRequest();
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            _context.Entry(service).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceExists(id))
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

        // POST: api/Service
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Service>> PostService(Service service)
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetService", new { id = service.Id }, service);
        }

        // DELETE: api/Service/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteService(int id)
        {
            if (_context.Services == null) return Problem("Entity set 'CouvMediatContext.Services'  is null.");

            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            service.DeletedAt = DateTime.UtcNow;

            _context.Entry(service).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceExists(id))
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

        private bool ServiceExists(int id)
        {
            return (_context.Services?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
