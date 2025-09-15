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
using System.Diagnostics;
using System.ComponentModel;

namespace backcore.Controllers
{
    public class ChannelResponse
    {
        public List<Channel> Datas { get; set; } = new List<Channel>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class ChannelController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ChannelController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Channel>>> GetAllChannels()
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            return await _context.Channels.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Channel
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Channel>>> GetChannels(int page, float perPage, string? name = "")
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            double count = 0;
            List<Channel> items = new List<Channel>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Channels.Count() / perPage);
                items = await _context.Channels
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            } 
            else
            {
                count = Math.Ceiling(_context.Channels.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Channels
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            /*
            var count = Math.Ceiling(_context.Channels.Count() / perPage);
            var items = await _context.Channels
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            */
            var response = new ChannelResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Channels.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Channel/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Channel>> GetChannel(int id)
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            var channel = await _context.Channels.FindAsync(id);
            if (channel == null) return NotFound();

            return channel;
        }

        // PUT: api/Channel/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChannel(int id, Channel channel)
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            if (id != channel.Id) return BadRequest();

            _context.Entry(channel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChannelExists(id))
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

        // POST: api/Channel
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Channel>> PostChannel(Channel channel)
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            _context.Channels.Add(channel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetChannel", new { id = channel.Id }, channel);
        }

        // DELETE: api/Channel/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChannel(int id)
        {
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");

            var channel = await _context.Channels.FindAsync(id);
            if (channel == null) return NotFound();

            channel.DeletedAt = DateTime.UtcNow;

            _context.Entry(channel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChannelExists(id))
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

        private bool ChannelExists(int id)
        {
            return (_context.Channels?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
