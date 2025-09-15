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
using MFile = backcore.Models.File;

namespace backcore.Controllers
{
    public class FormBodyComment
    {
        public Comment Comment { get; set; } = new Comment();
        public string File { get; set; } = String.Empty;
    }

    public class ResponseCr
    {
        public Comment Comment { get; set; } = new Comment();
        public MFile File { get; set; } = new MFile();
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class CommentController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IConfiguration _configuration;

        public CommentController(CouvMediatContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/Comment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comment>>> GetComments()
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            return await _context.Comments.OrderBy(_ => _.CreatedAt).ToListAsync();
        }

        // GET: api/Comment/OfDemande/{demandeId}
        [HttpGet("OfDemande/{demandeId}")]
        public async Task<ActionResult<IEnumerable<Comment>>> GetAllCommentsOfDemande(int demandeId)
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            return await _context.Comments.Include(_ => _.Motif).Where(_ => _.DemandeId == demandeId).Where(_ => _.Type == TypeComments.Commentaire).OrderByDescending (_ => _.CreatedAt).ToListAsync();
        }

        [HttpGet("CrOfDemande/{demandeId}")]
        public async Task<ActionResult<IEnumerable<ResponseCr>>> GetAllCommentsCrOfDemande(int demandeId)
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            List<Comment> comments = await _context.Comments.Include(_ => _.Motif)
                .Where(_ => _.DeletedAt == null)
                .Where(_ => _.DemandeId == demandeId)
                .Where(_ => _.Type == TypeComments.Commentaire)
                .OrderByDescending(_ => _.CreatedAt)
                .ToListAsync();

            List<ResponseCr> response = new List<ResponseCr>();

            foreach (Comment comment in comments)
            {
                MFile? file = await _context.Files
                    .Where(_ => _.DemandeId == demandeId)
                    .Where(_ => _.DeletedAt == null)
                    .Where(_ => _.ModelAttachId == comment.Id)
                    .Where(_ => _.ModelAttachType == "Comment")
                    .FirstOrDefaultAsync();

                response.Add(new ResponseCr
                {
                    Comment = comment,
                    File = file
                });

            }
            
            return Ok(response);

            //return await _context.Comments.Include(_ => _.Motif).Where(_ => _.DemandeId == demandeId).Where(_ => _.Type == TypeComments.Commentaire).OrderByDescending(_ => _.CreatedAt).ToListAsync();
        }


        // GET: api/Comment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Comment>> GetComment(int id)
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();

            return comment;
        }

        // PUT: api/Comment/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutComment(int id, Comment comment)
        {
            if (id != comment.Id) return BadRequest();
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            _context.Entry(comment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommentExists(id))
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

        // POST: api/Comment
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Comment>> PostComment(Comment comment)
        {
            if (_context.Comments == null) return NotFound();

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetComment", new { id = comment.Id }, comment);
        }

        // POST: api/Comment/CompteRendu
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("CompteRendu")]
        public async Task<ActionResult<Comment>> PostCommentCompteRendu(FormBodyComment formBody)
        {
            if (_context.Comments == null) return NotFound();
            if (_context.Files == null) return NotFound();

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            Comment comment = formBody.Comment;
            if (comment == null) return BadRequest();

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            if (formBody.File != String.Empty && formBody.File != null)
            {
                // Read file base64
                string[] base64Doc = formBody.File.Split(";base64,");
                string extension = base64Doc[0].Split("application/")[1];
                var document = System.Convert.FromBase64String(base64Doc[1]);

                // Generate name file base64
                int countFile = await _context.Files.CountAsync();
                string nameFile = "cm" + "_" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "_" + (countFile + 1) + "." + extension;

                // Store file in folder
                System.IO.File.WriteAllBytes($"{_configuration.GetSection("Document:PathStorage").Value}" + nameFile, document);

                // Initialise File
                MFile mFile = new MFile
                {
                    Name = nameFile,
                    Path = _configuration.GetSection("Document:Path").Value + "" + nameFile,
                    UserAttachId = user.Id,
                    UserAttachType = "Admin",
                    ModelAttachId = comment.Id,
                    ModelAttachType = "Comment",
                    DemandeId = formBody.Comment.DemandeId
                };
                _context.Files.Add(mFile);

                await _context.SaveChangesAsync();
            }

            return CreatedAtAction("GetComment", new { id = comment.Id }, comment);
        }


        // DELETE: api/Comment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments'  is null.");

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound();

            comment.DeletedAt = DateTime.UtcNow;

            _context.Entry(comment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CommentExists(id))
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

        private bool CommentExists(int id)
        {
            return (_context.Comments?.Any(e => e.Id == id)).GetValueOrDefault();
        }



    }
}
