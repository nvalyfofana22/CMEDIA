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
using Newtonsoft.Json.Linq;
using Microsoft.Office.Interop.Excel;

namespace backcore.Controllers
{
    public class OrganisationResponse
    {
        public List<Organisation> Datas { get; set; } = new List<Organisation>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class OrganisationController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public OrganisationController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Organisation>>> GetAllOrganisations()
        {
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            return await _context.Organisations.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Organisation
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Organisation>>> GetOrganisations(int page, float perPage, string? name = "")
        {
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            double count = 0;
            List<Organisation> items = new List<Organisation>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Organisations.Count() / perPage);
                items = await _context.Organisations
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Organisations.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Organisations
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Organisations.Count() / perPage);
            var items = await _context.Organisations
                .Where(d => d.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync();*/

            var response = new OrganisationResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Organisations.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Organisation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Organisation>> GetOrganisation(int id)
        {
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            var organisation = await _context.Organisations.Include(_ => _.Activites).Where(o => o.Id == id).FirstOrDefaultAsync();

            if (organisation == null) return NotFound();

            return organisation;
        }

        // PUT: api/Organisation/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrganisation(int id, Organisation organisation)
        {
            if (_context.Activites == null) return Problem("Entity set 'CouvMediatContext.Activites' is null.");
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            if (id != organisation.Id) return BadRequest();

            List<Activite> newActivites = organisation.Activites;
            organisation.Activites = new List<Activite>();

            _context.Database.ExecuteSqlRaw("DELETE FROM dbo.ActiviteOrganisation WHERE OrganisationId = " + organisation.Id);

            _context.Entry(organisation).State = EntityState.Modified;

            organisation.Activites.AddRange(newActivites);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrganisationExists(id))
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

        // POST: api/Organisation
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Organisation>> PostOrganisation(Organisation organisation)
        {
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            List<Activite> activites = organisation.Activites;

            organisation.Activites = new List<Activite>();

            _context.Organisations.Add(organisation);
            await _context.SaveChangesAsync();

            _context.Entry(organisation).State = EntityState.Modified;

            organisation.Activites.AddRange(activites);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrganisation", new { id = organisation.Id }, organisation);
        }

        // DELETE: api/Organisation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganisation(int id)
        {
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            var organisation = await _context.Organisations.FindAsync(id);
            if (organisation == null) return NotFound();

            organisation.DeletedAt = DateTime.UtcNow;

            _context.Entry(organisation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrganisationExists(id))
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

        private bool OrganisationExists(int id)
        {
            return (_context.Organisations?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
