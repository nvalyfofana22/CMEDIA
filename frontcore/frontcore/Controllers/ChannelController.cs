using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class ChannelController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public ChannelController(CouvMediatContext context)
        {
            _context = context;
        }

        // GET: api/Channel
        [HttpGet]
        public async Task<ActionResult<Channel>> GetChannel()
        {
            if (_context.Channels == null)
            {
                return NotFound();
            }
            var channel = await _context.Channels.FindAsync(1);

            if (channel == null)
            {
                return NotFound();
            }

            return channel;
        }
    }
}
