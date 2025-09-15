using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backcore.Context;
using MFile = backcore.Models.File;
using backcore.Models;
using Microsoft.AspNetCore.Authorization;

namespace backcore.Controllers
{
    public class FormBody
    {
        public Demande Demande { get; set; } = new Demande();
        public string File { get; set; } = String.Empty;
        public int Page { get; set; }
        public DateTime ParutionAt { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class FileController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IConfiguration _configuration;

        public FileController(CouvMediatContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/File/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MFile>> GetFile(int id)
        {
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files'  is null.");

            var file = await _context.Files.FindAsync(id);

            if (file == null) return NotFound();

            return file;
        }

        // POST: api/File
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MFile>> PostFile(FormBody formBody)
        {
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files'  is null.");

            String nameFile = String.Empty;

            if (formBody.File != string.Empty)
            {
                // Read file base64
                string[] base64Doc = formBody.File.Split(";base64,");
                string extension = base64Doc[0].Split("application/")[1];
                var document = System.Convert.FromBase64String(base64Doc[1]);

                // Generate name file base64
                int countFile = await _context.Files.CountAsync();

                nameFile = "cm" + "_" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "_" + (countFile + 1) + "." + extension;

              // Store file in folder
                System.IO.File.WriteAllBytes($"{_configuration.GetSection("Document:PathStorage").Value}" + nameFile, document);
            }

           
           // string nameFile = "cm" + "_" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "_" + (countFile + 1) + "." + extension;

          

            // Initialise File
            MFile mFile = new MFile
            {
                Name = nameFile,
                Path = _configuration.GetSection("Document:Path").Value + "" + nameFile,
                Page = formBody.Page,
                ParutionAt = formBody.ParutionAt,
                DemandeId = formBody.Demande.Id
            };
            _context.Files.Add(mFile);

            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFile", new { id = mFile.Id }, mFile);
        }
    }
}
