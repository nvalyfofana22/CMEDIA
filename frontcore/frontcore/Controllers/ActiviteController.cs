using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace frontcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class ActiviteController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ActiviteController(CouvMediatContext context)
        {
            _context = context;
        }

        // GET: api/Activite
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Activite>>> GetActivites()
        {
            if (_context.Activites == null) return NotFound();

            return await _context.Activites.Where(_ => _.DeletedAt == null).Where(a => a.Status == true).OrderBy(_ => _.Name).ToListAsync();
        }
    }
}
