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
using System.Diagnostics;
using System.Configuration;

namespace backcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class FacturationController : ControllerBase
    {
        private readonly CouvMediatContext _context;

     

        public FacturationController(CouvMediatContext context) 
        {
            _context = context;
     
        }

        // GET: api/Facturation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Facturation>> GetFacturation(int id)
        {
            if (_context.Facturations == null) return NotFound();

            var facturation = await _context.Facturations.FindAsync(id);

            if (facturation == null) return NotFound();

            return facturation;
        }

        [HttpGet("OfDemande/{demandeId}")]
        public async Task<ActionResult<IEnumerable<Facturation>>> GetAllFacturationsOfDemande(int demandeId)
        {
            if (_context.Facturations == null) return Problem("Entity set 'CouvMediatContext.Facturations' is null.");

            return await _context.Facturations.Where(_ => _.DemandeId == demandeId).OrderByDescending(_ => _.CreatedAt).ToListAsync();
            //return await _context.Facturations.Where(_ => _.Demandes.Any(_ => _.Id == demandeId)).OrderByDescending(_ => _.CreatedAt).ToListAsync();
        }

        // POST: api/Facturation
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Facturation>> PostFacturation(Facturation facturation) // ---- Modifier par Eric 25/06/2024
        {
            if (_context.Facturations == null) return Problem("Entity set 'CouvMediatContext.Facturations' is null.");
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            _context.Facturations.Add(facturation);

            await _context.SaveChangesAsync();



            //#region ------ // SEND MAIL TO DEMANDEUR ABOUT FACTURATION  // -------

            //        string? fullNameDemandeur = null;
            //        Demandeur? demandeur = null;
            //        string? demandeurEmail = "";
            //        string contactCommercial = _configuration.GetValue<string>("ParametresCMEDIA:ContactCommercial");

            //        var demande = _context.Demandes.Select(o=> new Demande(){
            //            DemandeurId = o.DemandeurId
            //        }).FirstOrDefault(v=>v.Id == facturation.DemandeId);

            //       if (demande != null){
            //         demandeur = _context.Demandeurs.Select(o => new Demandeur(){
            //            Name = o.Name
            //        }).FirstOrDefault(v => v.Id == demande.DemandeurId);

            //        if (demandeur != null) { fullNameDemandeur = demandeur.Name; demandeurEmail = demandeur.Email; }       
            //        }

            //       if( fullNameDemandeur != null){
            //        //--- envois de mail de facturation  au demandeur ------
            //        _emailService.SendEmail(demandeurEmail, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme  <b>" + fullNameDemandeur + "</b> ," +
            //         " <br/> pour votre reportage, veuillez prendre attache avec le service commercial. Contact : " +  contactCommercial + " ." +
            //         " <br/> <a href='http://cmedia.fratmat.info/'> Connectez-vous </a> à l'application pour plus de détail.");
            //     }

            //#endregion



            return CreatedAtAction("GetFacturation", new { id = facturation.Id }, facturation);
            
        }



        /*
        // GET: api/Facturation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Facturation>>> GetFacturations()
        {
            return await _context.Facturations.ToListAsync();
        }

        

        // PUT: api/Facturation/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFacturation(int id, Facturation facturation)
        {
            if (id != facturation.Id)
            {
                return BadRequest();
            }

            _context.Entry(facturation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacturationExists(id))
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

        

        // DELETE: api/Facturation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacturation(int id)
        {
            var facturation = await _context.Facturations.FindAsync(id);
            if (facturation == null)
            {
                return NotFound();
            }

            _context.Facturations.Remove(facturation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FacturationExists(int id)
        {
            return _context.Facturations.Any(e => e.Id == id);
        }
        */
    }
}
