using backcore.Context;
using backcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Office.Interop.Excel;

namespace backcore.Controllers
{
    public class MotifResponse
    {
        public List<Motif> Datas { get; set; } = new List<Motif>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class MotifController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public MotifController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Motif>>> GetAllMotifs()
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            return await _context.Motifs.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Subject).ToListAsync();
        }

        // GET: api/Motif
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Motif>>> GetMotifs(int page, float perPage, string? name = "")
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            double count = 0;
            List<Motif> items = new List<Motif>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Motifs.Count() / perPage);
                items = await _context.Motifs
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Subject)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Motifs.Where(_ => _.Subject.Contains(name)).Count() / perPage);
                items = await _context.Motifs
                    .Where(_ => _.Subject.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Subject)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Motifs.Count() / perPage);
            var items = await _context.Motifs
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Subject)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync(); */

            var response = new MotifResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Motifs.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Motif/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Motif>> GetMotif(int id)
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            var Motif = await _context.Motifs.FindAsync(id);
            if (Motif == null) return NotFound();

            return Motif;
        }

        // PUT: api/Motif/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotif(int id, Motif Motif)
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            if (id != Motif.Id) return BadRequest();

            _context.Entry(Motif).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MotifExists(id))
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

        // POST: api/Motif
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Motif>> PostMotif(Motif Motif)
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            _context.Motifs.Add(Motif);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMotif", new { id = Motif.Id }, Motif);
        }

        // DELETE: api/Motif/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotif(int id)
        {
            if (_context.Motifs == null) return Problem("Entity set 'CouvMediatContext.Motifs'  is null.");

            var Motif = await _context.Motifs.FindAsync(id);
            if (Motif == null) return NotFound();

            Motif.DeletedAt = DateTime.UtcNow;

            _context.Entry(Motif).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MotifExists(id))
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

        private bool MotifExists(int id)
        {
            return (_context.Motifs?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
