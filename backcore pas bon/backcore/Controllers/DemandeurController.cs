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

namespace backcore.Controllers
{
    public class DemandeurResponse
    {
        public List<Demandeur> Datas { get; set; } = new List<Demandeur>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class DemandeurController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public DemandeurController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Demandeur>>> GetAllDemandeurs()
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs' is null.");

            return await _context.Demandeurs.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Demandeur
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Demandeur>>> GetDemandeurs(int page, float perPage, string? name = "")
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            double count = 0;
            List<Demandeur> items = new List<Demandeur>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Demandeurs.Count() / perPage);
                items = await _context.Demandeurs
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Demandeurs.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Demandeurs
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Demandeurs.Count() / perPage);
            var items = await _context.Demandeurs
                .Where(d => d.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync();*/

            var response = new DemandeurResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Demandeurs.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Demandeur/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Demandeur>> GetDemandeur(int id)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            var demandeur = await _context.Demandeurs.FindAsync(id);

            if (demandeur == null) return NotFound();

            return demandeur;
        }

        // PUT: api/Demandeur/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDemandeur(int id, Demandeur demandeur)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            if (id != demandeur.Id) return BadRequest();

            _context.Entry(demandeur).State = EntityState.Modified;

            if(demandeur.Password != null && demandeur.Password != String.Empty)
            {
                demandeur.Password = BCrypt.Net.BCrypt.HashPassword(demandeur.Password);
            }
            else
            {
                _context.Entry(demandeur).Property(d => d.Password).IsModified = false;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemandeurExists(id))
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

        // POST: api/Demandeur
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Demandeur>> PostDemandeur(Demandeur demandeur)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            if (demandeur.Password != null && demandeur.Password != String.Empty)
            {
                demandeur.Password = BCrypt.Net.BCrypt.HashPassword(demandeur.Password);
            }

            _context.Demandeurs.Add(demandeur);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDemandeur", new { id = demandeur.Id }, demandeur);
        }

        // DELETE: api/Demandeur/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDemandeur(int id)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs' is null.");

            var demandeur = await _context.Demandeurs.FindAsync(id);
            if (demandeur == null) return NotFound();

            demandeur.DeletedAt = DateTime.UtcNow;

            _context.Entry(demandeur).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemandeurExists(id))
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

        private bool DemandeurExists(int id)
        {
            return (_context.Demandeurs?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
