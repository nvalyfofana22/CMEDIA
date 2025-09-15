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
using static backcore.Repositories.Enums;

namespace backcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class PlanificationController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IEmailService _emailService;

        public PlanificationController(CouvMediatContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: api/Planification/Demande/{demandeId}
        [HttpGet("Demande/{demandeId}")]
        public async Task<ActionResult<IEnumerable<Planification>>> GetPlanifications(int demandeId)
        {
            if (_context.Planifications == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            return await _context.Planifications.Include("User.Service").Include("User.Fonction").Where(_ => _.DemandeId==demandeId).Where(_ => _.DeletedAt == null).ToListAsync();
        }

        // GET: api/Planification/Demande/{demandeId}/{serviceId}/ByService
        [HttpGet("Demande/{demandeId}/{serviceId}/ByService")]
        public async Task<ActionResult<IEnumerable<Planification>>> GetPlanificationsByService(int demandeId, int serviceId)
        {
            if (_context.Planifications == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            return await _context.Planifications
                .Include("User.Service")
                .Include("User.Fonction")
                .Where(_ => _.User != null && _.User.ServiceId == serviceId)
                .Where(_ => _.DemandeId == demandeId)
                .Where(_ => _.DeletedAt == null)
                .ToListAsync();
        }

        // GET: api/Planification/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Planification>> GetPlanification(int id)
        {
            if (_context.Planifications == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            var planification = await _context.Planifications.FindAsync(id);

            if (planification == null) return NotFound();

            return planification;
        }

        // POST: api/Planification
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<Planification>> PostPlanification(Planification planification)
        {
            if (_context.Planifications == null) return Problem("Entity set 'CouvMediatContext.Organisations' is null.");

            //List<Demande> demandes = planification.Demandes;
            //List<User> users = planification.Users;

            //planification.Demande = planification.Demande;
            //planification.User = planification.User;
            Planification? planificationExist = await _context.Planifications
                .Where(_ => _.UserId == planification.UserId)
                .Where(_ => _.DemandeId == planification.DemandeId)
                .Where(_ => _.DeletedAt == null)
                .FirstOrDefaultAsync();

            if (planificationExist != null) return Ok();

            _context.Planifications.Add(planification);
            await _context.SaveChangesAsync();

            _context.Entry(planification).State = EntityState.Modified;

            //planification.Demandes.AddRange(demandes);
            //planification.Users.AddRange(users);

            await _context.SaveChangesAsync();

            /*var user = await _context.Users.Where(_ => _.Id == planification.UserId).FirstOrDefaultAsync();
            if (user != null)
            {
                var demande = await _context.Demandes.Where(_ => _.Id == planification.DemandeId).FirstOrDefaultAsync();
                _emailService.SendEmail(user.Email, "COUVERTRE MEDIATIQUE", "Bonjour Mr / Mme " + user.Name + "," +
                    " <br /> Vous avez ete affecte a une demande de couverture médiatique N° " + demande?.Identifiant + " sur la periode " + planification.StartAt + " au " + planification.EndAt);
            }*/

            return CreatedAtAction("GetPlanification", new { id = planification.Id }, planification);
        }

        // DELETE: api/Planification/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlanification(int id)
        {
            if (_context.Planifications == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            var planification = await _context.Planifications.FindAsync(id);
            if (planification == null) return NotFound();

            planification.DeletedAt = DateTime.Now;

            _context.Entry(planification).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlanificationExists(id))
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

        private bool PlanificationExists(int id)
        {
            return (_context.Planifications?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
