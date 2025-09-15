global using frontcore.Services.EmailService;
using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;

namespace frontcore.Controllers
{
    public class Credential
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public Demandeur demandeur { get; set; } = new Demandeur();
        public string token { get; set; } = string.Empty;
        public RefreshTokenResponse refreshToken { get; set; } = new RefreshTokenResponse();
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
   
    [Route("api/[controller]")]
    [ApiController]
    public class DemandeurController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public DemandeurController(CouvMediatContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }


        // GET: api/GetMe (Demandeur Authentificate)
        [Route("GetMe")]
        [HttpGet, Authorize]
        public ActionResult<Demandeur> GetMe()
        {
            if (_context.Demandeurs == null) return NotFound();

            var userEmail = User?.Identity?.Name;
            Demandeur demandeur = _context.Demandeurs.FirstOrDefault(e => e.Email == userEmail);

            if (demandeur == null) return NotFound();

            return demandeur;
        }

        // PUT: api/Demandeur/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}"), Authorize]
        public async Task<ActionResult<Demandeur>> PutDemandeur(int id, Demandeur demandeur)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            // Demandeur Connecter
            var userEmail = User?.Identity?.Name;
            var auth = _context.Demandeurs?.FirstOrDefault(d => d.Email == userEmail);
            if (auth == null) return NotFound();

            if (id != demandeur.Id || auth.Id != demandeur.Id || id != demandeur.Id) return BadRequest();

            List<string> errors = new List<string>();

            bool isLoginUnique = _context.Demandeurs!.Any(_ => _.Login == demandeur.Login);
            if (isLoginUnique && (auth.Login != demandeur.Login)) errors.Add("Login non disponible");

            bool isEmailunique = _context.Demandeurs!.Any(_ => _.Email == demandeur.Email);
            if (isEmailunique && (auth.Email != demandeur.Email)) errors.Add("Email non disponible");

            if (errors.Count > 0) return BadRequest(errors);

            auth.Email = demandeur.Email;
            auth.Login = demandeur.Login;
            auth.Name = demandeur.Name;
            auth.Address = demandeur.Address;

            _context.Entry(auth).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemandeurExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return demandeur;
        }

        // PUT: api/Demandeur/5/Password
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}/Password"), Authorize]
        public async Task<IActionResult> PutDemandeurPassword(int id, UpdatePasswordBody data)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            // Demandeur ID en paramentre
            var demandeur = _context.Demandeurs.FirstOrDefault(d => d.Id == id);
            if (demandeur == null) return BadRequest("Demandeur innexistant");

            // Demandeur Connecter
            var userEmail = User?.Identity?.Name;

            var auth = _context.Demandeurs.FirstOrDefault(d => d.Email == userEmail);
            if (auth == null) return NotFound();

            if (auth.Id != demandeur.Id) return BadRequest();

            if (!BCrypt.Net.BCrypt.Verify(data.OldPassword, auth.Password)) return BadRequest("Votre ancien mot de passe est incorrect");

            auth.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);

            _context.Entry(auth).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemandeurExists(id))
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


       
        // POST: api/Demandeur (Register)
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Demandeur>> PostDemandeur(Demandeur demandeur) // -- Modification Eric 24/06/2024
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            List<string> errors = new List<string>();

            bool isLoginUnique = _context.Demandeurs.Any(_ => _.Login == demandeur.Login);
            if (isLoginUnique) errors.Add("Login non disponible");

            bool isEmailunique = _context.Demandeurs.Any(_ => _.Email == demandeur.Email);
            if (isEmailunique) errors.Add("Email non disponible");

            if (errors.Count > 0) return BadRequest(errors);

            demandeur.Password = BCrypt.Net.BCrypt.HashPassword(demandeur.Password);

            _context.Demandeurs.Add(demandeur);
            await _context.SaveChangesAsync();

            _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme <b>" + demandeur.Name + " </b>," +
            " <br /> Votre demande d'inscription a été prise en compte. <br /> <br /> <a href='http://cmedia.fratmat.info/'> Connectez-vous </a> à l'application pour effectuer une demande.");

            return demandeur;
        }

        // POST: api/Login (Login)
      
        [Route("Login")]
        [HttpPost]
        public ActionResult<string> Login(Credential credential)
        {
            Demandeur auth = new Demandeur();
            bool validEmail = isValidMail(credential.Username);

            if (validEmail)
            {
                auth = _context.Demandeurs?.FirstOrDefault(e => e.Email == credential.Username);
            }
            else
            {
                auth = _context.Demandeurs?.FirstOrDefault(e => e.Login == credential.Username);
            }

            if (auth == null)
            {
                return BadRequest("Utilisateur Innexistant ou Information de connexion incorrecte");
            }

            if (!BCrypt.Net.BCrypt.Verify(credential.Password, auth.Password))
            {
                return BadRequest("Utilisateur Innexistant ou Information de connexion incorrecte");
            }

            var demandeur = _context.Demandeurs?.FirstOrDefault(d => d.Email == auth.Email);
            if (demandeur == null) return NotFound();

            string token = CreateToken(auth);
            var refreshToken = GenerateRefreshToken(demandeur);

            var loginResponse = new LoginResponse
            {
                demandeur = demandeur,
                token = token,
                refreshToken = refreshToken
            };

            return Ok(loginResponse);
        }

        [Route("RefreshToken")]
        [HttpPost]
        public ActionResult<string> RefreshToken(RefreshTokenBody data)
        {
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");

            var demandeur = _context.Demandeurs.FirstOrDefault(d => d.RefreshToken == data.RefreshToken);

            if (demandeur == null) return BadRequest("Invalid Refresh Token");
            else if (demandeur.TokenExpires < DateTime.Now) return BadRequest("Token Expired");

            string token = CreateToken(demandeur);

            var loginResponse = new LoginResponse
            {
                demandeur = demandeur,
                token = token
            };

            return Ok(loginResponse);
        }

        private bool DemandeurExists(int id)
        {
            return (_context.Demandeurs?.Any(e => e.Id == id)).GetValueOrDefault();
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

        private string CreateToken(Demandeur demandeur)
        {
            if (demandeur.Email == null) return String.Empty;

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, demandeur.Email)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(
                _configuration.GetSection("JWTSetting:SecurityKey").Value
            ));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        private RefreshTokenResponse GenerateRefreshToken(Demandeur demandeur)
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

                if (demandeur != null)
                {
                    demandeur.RefreshToken = refreshToken.Token;
                    demandeur.TokenCreated = refreshToken.Created;
                    demandeur.TokenExpires = refreshToken.Expires;

                    _context.SaveChanges();
                }

                return refreshToken;
            }
        }

        [HttpPost("ForgotPassword")]
        /* public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
         {
             var resetLink1 = "http://15.100.10.236:4200";
             var user = await _context.Demandeurs.FirstOrDefaultAsync(u => u.Email == model.Email);
             if (user == null)
                 return NotFound(new { message = "Email non trouvé" });

             string token = Guid.NewGuid().ToString();
             user.ResetToken = token;
             user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

             await _context.SaveChangesAsync();

             var resetLink = $"{resetLink1}/#/reset-password?token={token}";

             await _emailService.SendResetPasswordEmail(user.Email, resetLink); 

             return Ok(new { message = "Email envoyé" });
         }
 */

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
        {
            try
            {
                var resetLink1 = "http://15.100.10.236:4200";

                // Vérifie si l'email est bien passé
                if (string.IsNullOrWhiteSpace(model.Email))
                {
                    return BadRequest(new { message = "Email requis" });
                }

                var user = await _context.Demandeurs.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (user == null)
                {
                    return NotFound(new { message = "Email non trouvé" });
                }

                string token = Guid.NewGuid().ToString();
                user.ResetToken = token;
                user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

                await _context.SaveChangesAsync();

                var resetLink = $"{resetLink1}/#/reset-password?token={token}";

                await _emailService.SendResetPasswordEmail(user.Email, resetLink);

                return Ok(new { message = "Email envoyé" });
            }
            catch (Exception ex)
            {
                // Retourne l'erreur complète
                return StatusCode(500, new
                {
                    message = "Erreur serveur",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        public class ForgotPasswordRequest
        {
            public string Email { get; set; }
        }


        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest model)
        {
            var user = await _context.Demandeurs
                .FirstOrDefaultAsync(u => u.ResetToken == model.Token && u.ResetTokenExpiry > DateTime.UtcNow);

            if (user == null)
                return BadRequest(new { message = "Token invalide ou expiré" });

            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword); 
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Mot de passe réinitialisé avec succès" });
        }

        public class ResetPasswordRequest
        {
            public string Token { get; set; }
            public string NewPassword { get; set; }
        }


    }
}
