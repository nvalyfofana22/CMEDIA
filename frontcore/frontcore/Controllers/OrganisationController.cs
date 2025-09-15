using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace frontcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class OrganisationController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public OrganisationController(CouvMediatContext context)
        {
            _context = context;
        }

        // GET: api/Organisation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Organisation>>> GetOrganisations()
        {
            if (_context.Organisations == null) return NotFound();

            return await _context.Organisations.Where(_ => _.DeletedAt == null).Where(a => a.Status == true).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Organisations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Organisation>> GetOrganisation(int id)
        {
            if (_context.Organisations == null) return NotFound();

            var organisation = await _context.Organisations.FindAsync(id);

            if (organisation == null) return NotFound();

            return organisation;
        }

        // POST: api/Organisation8
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Organisation>> PostOrganisation(Organisation organisation)
        {
            if (_context.Organisations == null) return NotFound();

            List<string> errors = new List<string>();

            bool isEmailunique = _context.Organisations.Any(_ => _.Email == organisation.Email);
            if (isEmailunique) errors.Add("Email non disponible");

            if (errors.Count > 0) return BadRequest(errors);

            List<Activite> activites = organisation.Activites;

            organisation.Activites = new List<Activite>();

            _context.Organisations.Add(organisation);
            await _context.SaveChangesAsync();

            _context.Entry(organisation).State = EntityState.Modified;

            organisation.Activites.AddRange(activites);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrganisation", new { id = organisation.Id }, organisation);
        }
    }
}
