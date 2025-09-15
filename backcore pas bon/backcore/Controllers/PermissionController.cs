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

namespace backcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class PermissionController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public PermissionController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Permission>>> GetAllPermissions()
        {
            if (_context.Permissions == null) return Problem("Entity set 'CouvMediatContext.Permissions'  is null.");

            return await _context.Permissions.OrderBy(_ => _.Name).ToListAsync();
        }

    }
}
