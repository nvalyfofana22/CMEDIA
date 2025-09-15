using frontcore.Context;
using frontcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.Json;
using static frontcore.Repositories.Enums;
using static System.Net.Mime.MediaTypeNames;
using MFile = frontcore.Models.File;

namespace frontcore.Controllers
{
    public class DemandeResponse
    {
        public List<Demande> Datas { get; set; } = new List<Demande>();
        public int Pages { get; set; }
        public int Total { get; set; }
        public int CurrentPage { get; set; }
    }

    public class FormBodyDemande
    {
        public Demande Demande { get; set; } = new Demande();
        public string File { get; set; } = String.Empty;
    }

    public class DemandeDetailsResponse
    {
        public Demande? Data { get; set; } = new Demande();

        public List<Comment?> Comments { get; set; } = new List<Comment?>();

        public MFile? Document { get; set; }
    }

   
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class DemandeController : ControllerBase
    {
        private readonly CouvMediatContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public DemandeController(CouvMediatContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }

        // GET: api/Demande/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DemandeDetailsResponse>> GetDemande(int id)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files' is null.");
            if (_context.Comments == null) return Problem("Entity set 'CouvMediatContext.Comments' is null.");
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs' is null.");

            // Utilisateur Connecte
            var userEmail = User?.Identity?.Name;
            Demandeur demandeur = _context.Demandeurs.FirstOrDefault(e => e.Email == userEmail);
            if (demandeur == null) return NotFound();

            var demande = await _context.Demandes.FindAsync(id);
            if (demande == null) return NotFound();

            var response = new DemandeDetailsResponse { };

            if (demande.DemandeurId == demandeur.Id)
            {
                var file = await _context.Files.Where(_ => _.DemandeId == demande.Id).Where(_ => _.DeletedAt == null).Where(_ => _.UserAttachType == "Demandeur").Where(_ => _.UserAttachId == demandeur.Id).FirstOrDefaultAsync();
                List<Comment> comments = await _context.Comments.Where(_ => _.Type == TypeComments.MotifRejet).Where(_ => _.DemandeId == demande.Id).ToListAsync();

                response.Data = demande;
                response.Document = file;
                response.Comments = comments!;
            }

            return response;
            //var file = await _context.Files.Where(f => f.Demandes.Any(d => d.Id == demande.Id)).Where(d => d.DeletedAt == null).Where(d => d.ActionId == null).FirstOrDefaultAsync();
        }

        /*[HttpGet("test")]
        public async Task<ActionResult<DemandeDetailsResponse>> GetTest()
        {
            _emailService.SendEmail("nvaly.fofana@fratmat.info", "DEMANDE DE COUVERTRE MEDIATIQUE", "Bonjour Mr / Mme ");

            return Ok();
        }*/

        // GET: api/Demande
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Demande>>> GetDemandes(int page, float perPage)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes'  is null.");

            // Demandeur connecter
            var userEmail = User?.Identity?.Name;
            Demandeur? demandeur = _context.Demandeurs?.FirstOrDefault(e => e.Email == userEmail);

            if (demandeur == null) return NotFound();

            var count = Math.Ceiling(_context.Demandes.Count() / perPage);
            var items = await _context.Demandes.Include(_ => _.Organisation).Where(_ => _.DemandeurId == demandeur.Id).Where(_ => _.DeletedAt == null).OrderByDescending(_ => _.CreatedAt).Skip((page - 1) * (int)perPage).Take((int)perPage).ToListAsync();

            var response = new DemandeResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count,
                Total = (int)_context.Demandes.Count()
            };

            return Ok(response);
        }

        // PUT: api/Demande/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDemande(int id, FormBodyDemande formBody)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files' is null.");

            Demande demande = formBody.Demande;

            // Demandeur connecter
            var userEmail = User?.Identity?.Name;
            Demandeur demandeur = _context.Demandeurs?.FirstOrDefault(e => e.Email == userEmail);
            if (demandeur == null) return NotFound();

            if (id != demande.Id) return BadRequest();

            if (demande.DemandeurId == demandeur.Id)
            {
                demande.DemandeurId = demandeur.Id;
                if (demande.OrganisationId == 0) demande.OrganisationId = null;

                if (formBody.File != "" && formBody.File != null && formBody.File != String.Empty)
                {
                    var file = await _context.Files.Where(_ => _.DemandeId == demande.Id).Where(_ => _.DeletedAt == null).Where(_ => _.UserAttachType == "Demandeur").Where(_ => _.UserAttachId == demandeur.Id).FirstOrDefaultAsync();

                    if (file != null)
                    {
                        file.DeletedAt = DateTime.UtcNow;

                        _context.Entry(file).State = EntityState.Modified;
                        await _context.SaveChangesAsync();

                        await this.CreateFile(formBody.File, demande);
                    }
                }

                _context.Entry(demande).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DemandeExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return NoContent();
        }

        // POST: api/Demande
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
     
        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<Demande>> PostDemande(FormBodyDemande formBody, [FromServices] IHttpClientFactory factory) // Modification Eric 24/06/2024
        {
                    


            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes'  is null.");
            if (_context.Demandeurs == null) return Problem("Entity set 'CouvMediatContext.Demandeurs'  is null.");
            if (_context.Channels == null) return Problem("Entity set 'CouvMediatContext.Channels'  is null.");
            if (_context.Organisations == null) return Problem("Entity set 'CouvMediatContext.Organisations'  is null.");

            // Utilisateur Connecte
            var userEmail = User?.Identity?.Name;
            Demandeur demandeur = _context.Demandeurs.FirstOrDefault(e => e.Email == userEmail);
            if (demandeur == null) return NotFound();

            Demande demande = formBody.Demande;
            // Compte les elements de la BD
            int count = await _context.Demandes.CountAsync();

            // Find Channel
            Channel channel = _context.Channels.FirstOrDefault(c => c.Id == demande.ChannelId);
            if (channel == null) return NotFound();

            // Information de la demande
            demande.Identifiant = "CM" + "" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "" + (count + 1);
            demande.UserAttachId = demandeur.Id;
            demande.UserAttachType = "Demandeur";
            demande.DemandeurId = demandeur.Id;

            // Start Process Camunda
            demande.ProcessId = await this.StartProcessInstance(factory, demande, channel, demandeur);

            // Return Task Id Process Camunda
            string taskId = await this.GetTask(factory, demande, "id");

            // Complete Task Process Camuna
            await this.CompleteTask(factory, taskId);

            // Get Task Name of Process instance
            demande.Task = await this.GetTask(factory, demande, "name");

            // Creation de l'organisation
            if (demande.OrganisationId == 0)
            {
                demande.OrganisationId = null;
                demande.Organisation = null;
            }

            // Ajout de la demande
            _context.Demandes.Add(demande);
            await _context.SaveChangesAsync();

            if (formBody.File != String.Empty) await this.CreateFile(formBody.File, demande);

     

           _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour Mr / Mme <b> " + demandeur.Name + "</b> ," +
                " <br /> votre demande est en cours de traitement. Vous recevrez une notification par mail une fois votre demande traitée.");


            //if (demande is null)
            //{
            //    return NotFound();
            //}



            return CreatedAtAction("GetDemande", new { id = demande.Id }, demande);


         
    

        }

        // DELETE: api/Demande/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDemande(int id, [FromServices] IHttpClientFactory factory)
        {
            // Http Client
            HttpClient client = factory.CreateClient("camunda");

            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            var demande = await _context.Demandes.FindAsync(id);
            if (demande == null) return NotFound();

            // Envoie a camunda
            using var httpResponseMessage = await client.DeleteAsync($"process-instance/{demande.ProcessId}");
            httpResponseMessage.EnsureSuccessStatusCode();

            demande.DeletedAt = DateTime.UtcNow;
            demande.Status = false;

            _context.Entry(demande).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DemandeExists(id))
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

        private bool DemandeExists(int id)
        {
            return (_context.Demandes?.Any(e => e.Id == id)).GetValueOrDefault();
        }


        // START PROCESS INSTANCE
        private async Task<string> StartProcessInstance(IHttpClientFactory factory, Demande demande, Channel channel, Demandeur demandeur)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            HttpContent httpContent = new StringContent(
                JsonSerializer.Serialize(
                    new
                    {
                        variables = new
                        {
                            CreatedAt = new
                            {
                                value = DateTime.Now,
                                type = "String"
                            },
                            StartAt = new
                            {
                                value = demande.StartAt,
                                type = "String"
                            },
                            EndAt = new
                            {
                                value = demande.EndAt,
                                type = "String"
                            },
                            Channel = new
                            {
                                value = channel.Name,
                                type = "String"
                            },
                            Identifiant = new
                            {
                                value = demande.Identifiant,
                                type = "String"
                            },
                            Demandeur = new
                            {
                                value = demandeur.Name,
                                type = "String"
                            },
                            IsConforme = new
                            {
                                value = demande.IsConforme,
                                type = "Boolean"
                            },
                            PubliReportage = new
                            {
                                value = demande.IsPubliReportage,
                                type = "Boolean"
                            },
                            IsPlanifier = new
                            {
                                value = demande.IsPlanifier,
                                type = "Boolean"
                            },
                            IsReaffectation = new
                            {
                                value = demande.IsReaffectation,
                                type = "Boolean"
                            }
                        }
                    }
                ),
                Encoding.UTF8,
                Application.Json
            );

            HttpResponse = await client.PostAsync($"process-definition/key/{_configuration.GetSection("Camunda:DefinitionKey").Value}/start", httpContent);
            HttpResponse.EnsureSuccessStatusCode();
            if (HttpResponse.IsSuccessStatusCode)
            {
                var content = await HttpResponse.Content.ReadAsStringAsync();
                JObject obj = JObject.Parse(content);

                string? id = (string)obj["id"];

                if (id == null) return String.Empty;

                return id;
            }

            return String.Empty;
        }

        // GET TASK
        private async Task<string> GetTask(IHttpClientFactory factory, Demande demande, string field)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            HttpResponse = await client.GetAsync($"task?processInstanceId={demande.ProcessId}");
            HttpResponse.EnsureSuccessStatusCode();
            if (HttpResponse.IsSuccessStatusCode)
            {
                var content = await HttpResponse.Content.ReadAsStringAsync();
                dynamic dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject(content);

                string? task = dataObj?[0][field];

                if (task == null) return String.Empty;

                return task;
            }

            return String.Empty;
        }

        // COMPLETE TASK
        private async Task<string> CompleteTask(IHttpClientFactory factory, string taskId)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            HttpContent httpContent = new StringContent(
               JsonSerializer.Serialize(new { }),
               Encoding.UTF8,
               Application.Json
           );

            HttpResponse = await client.PostAsync($"task/{taskId}/complete", httpContent);
            HttpResponse.EnsureSuccessStatusCode();

            return String.Empty;
        }

        // CREATE FILE       
       
        private async Task<ActionResult<String>> CreateFile(string file, Demande demande)
        {
           /// if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files'  is null.");

            // Read file base64
            string[] base64Doc = file.Split(";base64,");
            string extension = base64Doc[0].Split("application/")[1];
            var document = System.Convert.FromBase64String(base64Doc[1]);
            //AllowCrossOrigin();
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
                DemandeId = demande.Id,
                UserAttachType = demande.UserAttachType,
                UserAttachId = demande.UserAttachId
            };

            // Enregistrement du fichier
            _context.Files.Add(mFile);
            await _context.SaveChangesAsync();
            return String.Empty;
        }


   

    }

}
