using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backcore.Context;
using backcore.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using backcore.Services.ActionService;

namespace backcore.Controllers
{
    public class Credential
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string AuthToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresIn { get; set; }
    }

    public class RefreshTokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime Expires { get; set; } = DateTime.Now;
    }

    public class RefreshTokenBody
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class UpdatePasswordBody
    {
        public string OldPassword { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UserResponse
    {
        public List<User> Datas { get; set; } = new List<User>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }


    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IConfiguration _configuration;

        public UserController(CouvMediatContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/User (All)
        [HttpGet, Authorize]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users' is null.");

            return await _context.Users.Where(_ => _.DeletedAt == null).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/User/ByService/1/isChef
        [HttpGet("ByService/{serviceId}/isChef"), Authorize]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsersByServiceIsChef(int serviceId)
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users' is null.");

            return await _context.Users.Where(_ => _.DeletedAt == null).Where(_ => _.ServiceId == serviceId).Where(_ => _.isChef == true).OrderBy(_ => _.Name).ToListAsync();
        }


        // GET: api/User/ByService/1
        [HttpGet("ByService/{serviceId}"), Authorize]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsersByService(int serviceId)
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users' is null.");

            return await _context.Users.Where(_ => _.DeletedAt == null).Where(_ => _.ServiceId == serviceId).OrderBy(_ => _.Name).ToListAsync();
        }

        // GET: api/User
        [HttpGet("{page}/{perPage}"), Authorize]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers(int page, float perPage, string? name = "")
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users'  is null.");

            double count = 0;
            List<User> items = new List<User>();

            if (name == String.Empty || name == null)
            {
                count = Math.Ceiling(_context.Users.Count() / perPage);
                items = await _context.Users
                    .Include(u => u.Service)
                    .Include(u => u.Fonction)
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }
            else
            {
                count = Math.Ceiling(_context.Users.Where(_ => _.Name.Contains(name)).Count() / perPage);
                items = await _context.Users
                    .Include(u => u.Service)
                    .Include(u => u.Fonction)
                    .Where(_ => _.Name.Contains(name))
                    .Where(d => d.DeletedAt == null)
                    .OrderBy(_ => _.Name)
                    .Skip((page - 1) * (int)perPage)
                    .Take((int)perPage)
                    .ToListAsync();
            }

            /*var count = Math.Ceiling(_context.Users.Count() / perPage);
            var items = await _context.Users
                .Include(u => u.Service)
                .Include(u => u.Fonction)
                .Where(d => d.DeletedAt == null)
                .OrderBy(_ => _.Name)
                .Skip((page - 1) * (int)perPage)
                .Take((int)perPage)
                .ToListAsync();*/

            var response = new UserResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Users.Where(_ => _.DeletedAt == null).Count()
            };

            return Ok(response);
        }

        // GET: api/User/5
        [HttpGet("{id}"), Authorize]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users'  is null.");

            var user = await _context.Users.Include(_ => _.Fonction).Include(_ => _.Service).Include(_ => _.Roles).Where(_ => _.Id == id).FirstOrDefaultAsync();
            if (user == null) return NotFound();

            return user;
        }

        // PUT: api/User/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (_context.Roles == null) return Problem("Entity set 'CouvMediatContext.Roles'  is null.");
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users'  is null.");

            if (id != user.Id) return BadRequest();

            List<Role> newRoles = user.Roles;
            user.Roles = new List<Role>();

            _context.Database.ExecuteSqlRaw("DELETE FROM dbo.RoleUser WHERE UserId = " + user.Id);

            _context.Entry(user).State = EntityState.Modified;

            if (user.Password != null && user.Password != String.Empty)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            else
            {
                _context.Entry(user).Property(u => u.Password).IsModified = false;
            }

            user.Roles.AddRange(newRoles);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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

        // POST: api/User
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost, Authorize]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users' is null.");

            if (user.Password != null && user.Password != String.Empty)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }

            List<Role> roles = user.Roles;
            user.Roles = new List<Role>();

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _context.Entry(user).State = EntityState.Modified;

            user.Roles.AddRange(roles);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUser", new { id = user.Id }, user);
        }

        // DELETE: api/User/5
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users'  is null.");

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.DeletedAt = DateTime.UtcNow;

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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

        private bool UserExists(int id)
        {
            return (_context.Users?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        // POST: api/User/Login (Login)
        [Route("Login")]
        [HttpPost]
        public ActionResult<string> Login(Credential credential)
        {
            User? auth = new User();
            bool validEmail = isValidMail(credential.Username);

            if (validEmail) auth = _context.Users?.FirstOrDefault(e => e.Email == credential.Username);
            else auth = _context.Users?.FirstOrDefault(e => e.Login == credential.Username);

            if (auth == null) return BadRequest("Utilisateur Innexistant ou Information de connexion incorrecte");

            if (auth.Password != null)
                if (!BCrypt.Net.BCrypt.Verify(credential.Password, auth.Password))
                    return BadRequest("Utilisateur Innexistant ou Information de connexion incorrecte");

            var user = _context.Users?.FirstOrDefault(d => d.Email == auth.Email);
            if (user == null) return NotFound();

            string token = CreateToken(auth);
            var refreshToken = GenerateRefreshToken(user);

            var loginResponse = new LoginResponse
            {
                AuthToken = token,
                RefreshToken = refreshToken.Token,
                ExpiresIn = refreshToken.Expires
            };

            return Ok(loginResponse);
        }

        // GET: api/GetMe (Demandeur Authentificate)
        [Route("GetMe")]
        [HttpGet, Authorize]
        public ActionResult<User> GetMe()
        {
            if (_context.Users == null) return Problem("Entity set 'CouvMediatContext.Users'  is null.");

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.Include(_ => _.Fonction).Include(_ => _.Roles).ThenInclude(_ => _.Permissions).FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NotFound();

            return user;
        }

        private bool isValidMail(string mail)
        {
            try
            {
                new MailAddress(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string CreateToken(User user)
        {
            if (user.Email == null) return String.Empty;

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(
                _configuration.GetSection("JWTSetting:SecurityKey").Value
            ));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        private RefreshTokenResponse GenerateRefreshToken(User user)
        {
            var randumNumber = new byte[64];

            using (var randomNumberGenerator = RandomNumberGenerator.Create())
            {
                randomNumberGenerator.GetBytes(randumNumber);

                var refreshToken = new RefreshTokenResponse
                {
                    Token = Convert.ToBase64String(randumNumber),
                    Expires = DateTime.Now.AddHours(8),
                    Created = DateTime.Now
                };

                if (user != null)
                {
                    user.RefreshToken = refreshToken.Token;
                    user.TokenCreated = refreshToken.Created;
                    user.TokenExpires = refreshToken.Expires;

                    _context.SaveChanges();
                }

                return refreshToken;
            }
        }

    }
}
