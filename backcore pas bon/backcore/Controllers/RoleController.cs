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
using System.Data;
using Microsoft.Office.Interop.Excel;

namespace backcore.Controllers
{
    public class RoleResponse
    {
        public List<Role> Datas { get; set; } = new List<Role>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    public class FormBodyRole
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<int> Permissions { get; set; } = new List<int>();
        public bool Status { get; set; } = true;
    }

    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class RoleController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public RoleController(CouvMediatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetAllRoles()
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");

            return await _context.Roles.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/Role
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles(int page, float perPage, string? name = "")
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");

            double count = 0;
            List<Role> items = new List<Role>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Roles.Count() / perPage);
                items = await _context.Roles
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Roles.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Roles
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Roles.Count() / perPage);
            var items = await _context.Roles
                .Where(_ => _.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync(); */

            var response = new RoleResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Roles.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/Role/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");

            var role = await _context.Roles.Include(_ => _.Permissions).Where(_ => _.Id == id).FirstOrDefaultAsync();
            if (role == null) return NotFound();

            return role;
        }

        // PUT: api/Role/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRole(int id, FormBodyRole formBody)
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles' is null.");
            if (_context.Permissions == null) return Problem("Entity set 'CouvMediatContext.Permissions' is null.");

            if (id != formBody.Id) return BadRequest();

            var role = await _context.Roles.Where(_ => _.Id == id).FirstOrDefaultAsync();
            if (role == null) return NotFound();

            List<Permission> permissons = new List<Permission>();
            permissons = _context.Permissions.Where(_ => formBody.Permissions.Contains(_.Id)).ToList();

            _context.Database.ExecuteSqlRaw("DELETE FROM dbo.PermissionRole WHERE RoleId = " + role.Id);

            role.Name = formBody.Name;
            role.Status = formBody.Status;
            role.Permissions.AddRange(permissons);

            _context.Entry(role).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(id))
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

        // POST: api/Role
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Role>> PostRole(FormBodyRole formBody)
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");

            List<Permission> permissons = new List<Permission>();
            permissons = _context.Permissions.Where(_ => formBody.Permissions.Contains(_.Id)).ToList();

            Role role = new Role();
            role.Name = formBody.Name;
            role.Status = formBody.Status;
            role.Permissions.AddRange(permissons);

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRole", new { id = role.Id }, role);

            /*
            List<Permission> permissons = role.Permissions;
            role.Permissions = new List<Permission>();

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            _context.Entry(role).State = EntityState.Modified;

            role.Permissions.AddRange(permissons);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRole", new { id = role.Id }, role);*/
        }

        // DELETE: api/Role/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");

            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            role.DeletedAt = DateTime.UtcNow;

            _context.Entry(role).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(id))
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

        private bool RoleExists(int id)
        {
            return (_context.Roles?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
