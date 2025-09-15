using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static frontcore.Repositories.Enums;

namespace frontcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class CommentController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public CommentController(CouvMediatContext context)
        {
            _context = context;
        }

        // GET: api/Comment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Comment>> GetComment(int id)
        {
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments' is null.");

            var comment = await _context.Comments.FindAsync(id);

            if (comment == null) return NotFound();

            return comment;
        }

        // POST: api/Comment
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Comment>> PostComment(Comment comment)
        {
            if (_context.Comments == null) return NotFound();

            comment.Type = TypeComments.DemandeAnnulation;

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetComment", new { id = comment.Id }, comment);
        }
    }
}
