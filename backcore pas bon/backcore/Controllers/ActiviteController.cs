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
using Microsoft.CodeAnalysis;
using Microsoft.Office.Interop.Excel;

namespace backcore.Controllers
{
    public class ActiviteResponse
    {
        public List<Activite> Datas { get; set; } = new List<Activite>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class ActiviteController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ActiviteController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Activite>>> GetAllActivites()
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites'  is null.");

            return await _context.Activites.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Activite
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Activite>>> GetActivites(int page, float perPage, string? name = "")
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites' is null.");

            double count = 0;
            List<Activite> items = new List<Activite>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Activites.Count() / perPage);
                items = await _context.Activites
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Activites.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Activites
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }


            /*
            var count = Math.Ceiling(_context.Activites.Count() / perPage);
            var items = await _context.Activites
                .Where(d => d.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync();
            */

            var response = new ActiviteResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Activites.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Activite/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Activite>> GetActivite(int id)
        {
            if (id == 0) return NotFound();
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites'  is null.");

            var activite = await _context.Activites.FindAsync(id);

            if (activite == null) return NotFound();

            return activite;
        }

        // PUT: api/Activite/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActivite(int id, Activite activite)
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites'  is null.");

            if (id != activite.Id) return BadRequest();

            _context.Entry(activite).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActiviteExists(id))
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

        // POST: api/Activite
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Activite>> PostActivite(Activite activite)
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites'  is null.");

            _context.Activites.Add(activite);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetActivite", new { id = activite.Id }, activite);
        }

        // DELETE: api/Activite/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActivite(int id)
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites'  is null.");

            var activite = await _context.Activites.FindAsync(id);
            if (activite == null) return NotFound();

            activite.DeletedAt = DateTime.UtcNow;

            _context.Entry(activite).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActiviteExists(id))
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

        private bool ActiviteExists(int id)
        {
            return (_context.Activites?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
