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
using System.Threading.Channels;

namespace backcore.Controllers
{
    public class FonctionResponse
    {
        public List<Fonction> Datas { get; set; } = new List<Fonction>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class FonctionController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public FonctionController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fonction>>> GetAllFonctions()
        {
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            return await _context.Fonctions.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Fonction
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Fonction>>> GetFonctions(int page, float perPage, string? name = "")
        {
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            double count = 0;
            List<Fonction> items = new List<Fonction>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Fonctions.Count() / perPage);
                items = await _context.Fonctions
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Fonctions.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Fonctions
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Fonctions.Count() / perPage);
            var items = await _context.Fonctions
                .Where(d => d.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync(); */

            var response = new FonctionResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Fonctions.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Fonction/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fonction>> GetFonction(int id)
        {
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            var fonction = await _context.Fonctions.FindAsync(id);
            if (fonction == null) return NotFound();

            return fonction;
        }

        // PUT: api/Fonction/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFonction(int id, Fonction fonction)
        {
            if (id != fonction.Id) return BadRequest();
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            _context.Entry(fonction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FonctionExists(id))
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

        // POST: api/Fonction
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Fonction>> PostFonction(Fonction fonction)
        {
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            _context.Fonctions.Add(fonction);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFonction", new { id = fonction.Id }, fonction);
        }

        // DELETE: api/Fonction/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFonction(int id)
        {
            if (_context.Fonctions == null) return Problem("Entity set 'CouvMediatContext.Fonctions'  is null.");

            var fonction = await _context.Fonctions.FindAsync(id);
            if (fonction == null) return NotFound();

            fonction.DeletedAt = DateTime.UtcNow;

            _context.Entry(fonction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FonctionExists(id))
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

        private bool FonctionExists(int id)
        {
            return (_context.Fonctions?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
