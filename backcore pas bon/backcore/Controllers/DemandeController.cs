using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backcore.Context;
using backcore.Models;
using Newtonsoft.Json.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using MFile = backcore.Models.File;
using System.Globalization;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace backcore.Controllers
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
        public List<string> Files { get; set; } = new List<string>();
    }

    public class DemandeDetailsResponse
    {
        public Demande Data { get; set; } = new Demande();
        public List<MFile> Documents { get; set; } = new List<MFile>();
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

        

        // GET: api/Demande/Total
        [HttpGet("Total")]
        public async Task<ActionResult<IEnumerable<int>>> GetTotal([FromServices] IHttpClientFactory factory)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            int? total = 0;

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.Include("Roles.Permissions").FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            List<Role> roles = user.Roles;

            IEnumerable<IEnumerable<String?>> permissionsList = roles.Select(_ => _.Permissions.Select(_ => _.Name));
            var permissions = permissionsList.SelectMany(_ => _).Distinct();

            // Http Client
            HttpClient client = factory.CreateClient("camunda");

            // Envoie a camunda
            HttpContent httpContentCount = new StringContent(
                JsonSerializer.Serialize(
                    new
                    {
                        processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                        candidateGroups = permissions
                    }
                ),
                Encoding.UTF8,
                Application.Json
            );
            using var httpResponseCount = await client.PostAsync($"task/count", httpContentCount);
            httpResponseCount.EnsureSuccessStatusCode();
            if (httpResponseCount.IsSuccessStatusCode)
            {
                var contentCountStream = await httpResponseCount.Content.ReadAsStringAsync();

                JObject objCount = JObject.Parse(contentCountStream);

                total = (int)objCount["count"]!;
            }

            return Ok(total);
        }

        // GET: api/Demande
        [HttpGet("{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Demande>>> GetDemandes(int page, float perPage, [FromServices] IHttpClientFactory factory)
        {

            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            int total = 0;
            double pages = 0;
            HttpContent httpContent;
            HttpContent httpContentCount;
            var premier = (page * perPage) - perPage;
            List<Object> sorting = new List<Object>();
            sorting.Add(new
            {
                sortBy = "created",
                sortOrder = "desc"
            });

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.Include("Roles.Permissions").FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            List<Role> roles = user.Roles;

            IEnumerable<IEnumerable<String?>> permissionsList = roles.Select(_ => _.Permissions.Select(_ => _.Name));
            var permissions = permissionsList.SelectMany(_ => _).Distinct();

            List<Demande> items = new List<Demande>();

            // Http Client
            HttpClient client = factory.CreateClient("camunda");

            if (user.isChef && user.ServiceId != 2)
            {
                List<Object> taskVars = new List<Object>();
                taskVars.Add(new
                {
                    name = "ServiceId",
                    value = user.ServiceId,
                    @operator = "eq"
                });




                httpContentCount = new StringContent(
                    JsonSerializer.Serialize(
                        new
                        {
                            processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                            candidateGroups = permissions,
                            processVariables = taskVars,
                        }
                    ),
                    Encoding.UTF8,
                    Application.Json
                );

                httpContent = new StringContent(
                    JsonSerializer.Serialize(
                        new
                        {
                            processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                            sorting = sorting,
                            candidateGroups = permissions,
                            processVariables = taskVars
                        }
                    ),
                    Encoding.UTF8,
                    Application.Json
  );




            }
            else
            {


                //TODO: A REVOIR CAR LA FONCTION ID PEUT ETRE DIFFERENT. TOUVER UNE MEILLEURE APPROCHE A L'AVENIR
                if (user.FonctionId == 12)
                {
                    List<Object> taskVars = new List<Object>();
                    taskVars.Add(new
                    {
                        name = "ServiceId",
                        value = user.ServiceId,
                        @operator = "eq"
                    });

                    httpContentCount = new StringContent(
                        JsonSerializer.Serialize(
                            new
                            {
                                processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                                candidateGroups = permissions,
                                processVariables = taskVars
                            }
                        ),
                        Encoding.UTF8,
                        Application.Json
                    );

                    httpContent = new StringContent(
                        JsonSerializer.Serialize(
                            new
                            {
                                processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                                candidateGroups = permissions,
                                processVariables = taskVars,
                                sorting = sorting
                            }
                        ),
                        Encoding.UTF8,
                        Application.Json
                    );
                }
                else
                {
                    httpContentCount = new StringContent(
                        JsonSerializer.Serialize(
                            new
                            {
                                processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                                candidateGroups = permissions
                            }
                        ),
                        Encoding.UTF8,
                        Application.Json
                    );

                    httpContent = new StringContent(
                        JsonSerializer.Serialize(
                            new
                            {
                                processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                                candidateGroups = permissions,
                                sorting = sorting
                            }
                        ),
                        Encoding.UTF8,
                        Application.Json
                    );
                }

            }

            using var httpResponseCount = await client.PostAsync($"task/count", httpContentCount);
            httpResponseCount.EnsureSuccessStatusCode();
            if (httpResponseCount.IsSuccessStatusCode)
            {
                var contentCountStream = await httpResponseCount.Content.ReadAsStringAsync();

                JObject objCount = JObject.Parse(contentCountStream);

                total = (int)objCount["count"]!;
                pages = Math.Ceiling(total / perPage);
            }

            using var httpResponseMessage = await client.PostAsync($"task?firstResult={premier}&maxResults={perPage}", httpContent);
            httpResponseMessage.EnsureSuccessStatusCode();
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                var contentDataStream = await httpResponseMessage.Content.ReadAsStringAsync();
                dynamic? dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject(contentDataStream);

                if (dataObj != null)
                {
                    foreach (var obj in dataObj)
                    {
                        string id = obj["processInstanceId"];
                        Demande? item = _context.Demandes.Include(d => d.Organisation).Include(d => d.Demandeur).Include(d => d.Channel).Include(d => d.User.Service).FirstOrDefault(d => d.ProcessId == id);

                        if (item != null) items.Add(item);
                    }
                }
            }

            var response = new DemandeResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)pages,
                Total = total
            };

            return Ok(response);


        }


        [HttpGet("Filtre/{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Demande>>> GetDemandesFiltre(int page, float perPage, [FromServices] IHttpClientFactory factory)
        {
             if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            var count = Math.Ceiling(_context.Demandes.Count() / perPage);
            var items = await _context.Demandes.Where(_ => _.DeletedAt==null).Include(d => d.Organisation).Include(d => d.Demandeur).Include(d => d.Channel).Where(d => d.User.ServiceId == user.ServiceId).OrderByDescending(_ => _.StartAt).Skip((page - 1) * (int)perPage).Take((int)perPage).ToListAsync();

            var response = new DemandeResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count
            };

            return Ok(response);

            /*if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.Include("Roles.Permissions").FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            List<Role> roles = user.Roles;

            IEnumerable<IEnumerable<String?>> permissionsList = roles.Select(_ => _.Permissions.Select(_ => _.Name));
            var permissions = permissionsList.SelectMany(_ => _).Distinct();

            List<Demande> items = new List<Demande>();

            double pages = 0;

            // Http Client
            HttpClient client = factory.CreateClient("camunda");

            // Envoie a camunda
            HttpContent httpContentCount;
            int total = 0;
            if (user.isChef)
            {
                List<Object> taskVars = new List<Object>();
                taskVars.Add(new
                {
                    name = "ServiceId",
                    value = user.ServiceId,
                    @operator = "eq"
                });
                httpContentCount = new StringContent(
                   JsonSerializer.Serialize(
                       new
                       {
                           processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                           processVariables = taskVars,
                       }
                   ),
                   Encoding.UTF8,
                   Application.Json
               );

            }
            else
            {
                httpContentCount = new StringContent(
                   JsonSerializer.Serialize(
                       new
                       {
                           processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                           candidateGroups = permissions
                       }
                   ),
                   Encoding.UTF8,
                   Application.Json
               );
            }


            using var httpResponseCount = await client.PostAsync($"task/count", httpContentCount);
            httpResponseCount.EnsureSuccessStatusCode();
            if (httpResponseCount.IsSuccessStatusCode)
            {
                var contentCountStream = await httpResponseCount.Content.ReadAsStringAsync();

                JObject objCount = JObject.Parse(contentCountStream);

                total = (int)objCount["count"]!;
                pages = Math.Ceiling(total / perPage);
            }

            // Initialisation des informations pour camunda
            List<Object> sorting = new List<Object>();
            List<Object> parameters = new List<Object>();
            parameters.Add(new
            {
                variable = "StartAt",
                type = "String"
            });
            sorting.Add(new
            {
                sortBy = "taskVariable",
                sortOrder = "desc",
                parameters = parameters
            });

            HttpContent httpContent;

            if (user.isChef)
            {
                List<Object> taskVars = new List<Object>();
                taskVars.Add(new
                {
                    name = "ServiceId",
                    value = user.ServiceId,
                    @operator = "eq"
                });

                httpContent = new StringContent(
                    JsonSerializer.Serialize(
                        new
                        {
                            processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                            sorting = sorting,
                            processVariables = taskVars
                        }
                    ),
                    Encoding.UTF8,
                    Application.Json
                );


            }
            else
            {
                httpContent = new StringContent(
                   JsonSerializer.Serialize(
                       new
                       {
                           processDefinitionKey = _configuration.GetSection("Camunda:DefinitionKey").Value,
                           candidateGroups = permissions,
                           sorting = sorting
                       }
                   ),
                   Encoding.UTF8,
                   Application.Json
               );
            }

            var premier = (page * perPage) - perPage;
            using var httpResponseMessage = await client.PostAsync($"task?firstResult={premier}&maxResults={perPage}", httpContent);
            httpResponseMessage.EnsureSuccessStatusCode();
            if (httpResponseMessage.IsSuccessStatusCode)
            {
                var contentDataStream = await httpResponseMessage.Content.ReadAsStringAsync();
                dynamic? dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject(contentDataStream);

                if (dataObj != null)
                {
                    foreach (var obj in dataObj)
                    {
                        string id = obj["processInstanceId"];
                        Demande? item = _context.Demandes.Include(d => d.Organisation).Include(d => d.Demandeur).Include(d => d.Channel).Include(d => d.User.Service).FirstOrDefault(d => d.ProcessId == id);
                        if (item != null) items.Add(item);
                    }
                }
            }

            var response = new DemandeResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)pages,
                Total = total
            };

            return Ok(response);*/
        }


        // GET: api/Demande/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DemandeDetailsResponse>> GetDemande(int id)
        {
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files' is null.");
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            var demande = _context.Demandes.Include("User.Service").Include(d => d.Demandeur).Include(_ => _.Channel).Include(_ => _.Organisation).Include(_ => _.User).FirstOrDefault(_ => _.Id == id);
            if (demande == null) return NotFound();

            var files = await _context.Files.Where(_ => _.DemandeId == demande.Id).Where(_ => _.DeletedAt == null).OrderByDescending(_ => _.CreatedAt).ToListAsync();
            if (files == null) files = new List<MFile>();

            var response = new DemandeDetailsResponse
            {
                Data = demande,
                Documents = files
            };

            return response;
        }
        
        // GET: api/Historique
        [HttpGet("Historique/{page}/{perPage}")]
        public async Task<ActionResult<IEnumerable<Demande>>> GetHistorique(int page, float perPage)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes' is null.");

            var count = Math.Ceiling(_context.Demandes.Count() / perPage);
            var items = await _context.Demandes.Include(d => d.Organisation).Include(d => d.Demandeur).Include(d => d.Channel).Include(d => d.User.Service).OrderByDescending(_ => _.CreatedAt).Skip((page - 1) * (int)perPage).Take((int)perPage).ToListAsync();

            var response = new DemandeResponse
            {
                Datas = items,
                CurrentPage = page,
                Pages = (int)count
            };

            return Ok(response);
        }

        
        // PUT: api/Demande/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDemande(int id, FormBodyDemande formBody, [FromServices] IHttpClientFactory factory)
        {
            Demande demande = formBody.Demande;

            if (id != demande.Id) return BadRequest();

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

            if (formBody.Files.Count > 0) await this.CreateFile(formBody.Files, demande);

            await this.UpdateProcessInstance(factory, demande);

            return NoContent();
        }


        // PUT: api/Demande/5/Complete
        [HttpPut("{id}/Complete")]
        public async Task<IActionResult> PutDemandeComplete(int id, FormBodyDemande formBody, [FromServices] IHttpClientFactory factory) // -- Modification Eric 26/06/2024
        {
            Demande demande = formBody.Demande;
            string contactCommercial = _configuration.GetValue<string>("ParametresCMEDIA:ContactCommercial");
            string libelleChefServiceRegie = _configuration.GetValue<string>("ParametresCMEDIA:LibelleChefServiceRegie");

            if (id != demande.Id) return BadRequest();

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

            await this.UpdateProcessInstance(factory, demande);
            string taskId = await this.GetTask(factory, demande, "id");
            await this.CompleteTask(factory, taskId);

            string state = await this.GetTask(factory, demande, "name");
            if (state != null && state != String.Empty) demande.Task = state;

            _context.Entry(demande).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            if (formBody.Files.Count > 0) await this.CreateFile(formBody.Files, demande);

            if (!demande.IsConforme || !demande.IsPlanifier) 
            {
                if (_context.Comments != null)
                {
                    //Comment? comment = await _context.Comments.Where(_ => _.Name == TypeComment.Motif_Rejet).Where(_ => _.DemandeId == demande.Id).OrderByDescending(_ => _.CreatedAt).FirstOrDefaultAsync();
                    //this.SendMail("Rejet Demande: ", demande.Demandeur.Email, " Bonjour M / Mme " + demande.Demandeur.Name + " Votre demande a ete rejeter car: " + comment.Description);
                }
            }

            if (demande.ClotureAt != null)
            {
                //this.SendMail("Cloture demande: ", demande.Demandeur.Email, " Bonjour M / Mme " + demande.Demandeur.Name + " Votre demande vient d'etre effectuer et parrait dans le journal du: a la page ");
            }

            if (demande.Demandeur != null && demande != null && demande.IsPubliReportage != null && demande.IsPubliReportage == true)
            {
                if (demande.Task == "FACTURATION")  // --- Modifier Eric 26/06/2024
                {

                    Demandeur demandeur = demande.Demandeur;
                    List<string> mailsChefservice = new List<string>();
                    string listeAdressAdmin = _configuration.GetValue<string>("ParametresCMEDIA:MailAdmin");

                    var fonction =  _context.Fonctions.FirstOrDefault(p => p.Name == _configuration.GetValue<string>("ParametresCMEDIA:LibelleChefServiceRegie") && p.Status == true);

                    //_emailService.SendEmail(demandeur.Email, "DEMANDE DE COUVERTRE MEDIATIQUE", "Bonjour Mr / Mme " + demandeur.Name + "," +
                    //    " <br /> Pour votre reportage, veuillez prendre attache avec le service commercial.");


                    _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme  <b>" + demandeur.Name + "</b> ," +
                        " <br/>pour votre reportage, veuillez prendre attache avec le service commercial. Contact : " + contactCommercial + " .");

                    if(fonction != null)
                    {
                        int fonctionId = fonction.Id;
                        foreach (var item in _context.Users.Where(o=> o.FonctionId == fonctionId && o.Status == true).ToList())
                        {
                            mailsChefservice.Add(item.Email);
                        }                      

                    }

                     
                    if(mailsChefservice.Count() > 0)  // --- Modifier Eric 26/06/2024
                    {
                        for (int i = 0; i < mailsChefservice.Count(); i++)
                        {
                            _emailService.SendEmail(mailsChefservice[i], "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour Service Régie, " +
                            " <br/> le client M. / Mme <b> " + demandeur.Name + " </b>," +
                            " <br/> souhaite effectuer un publi-reportage. " +
                            " <br/> Prière de prendre attache avec lui au : <b>" + demandeur.Phone + "</b>.");
                        }
                    }
                    else
                    {
                        foreach (var item in listeAdressAdmin.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            _emailService.SendEmail(item.Trim(), "C-MEDIA (COUVERTURE MEDIATIQUE) Erreur", "Bonjour Developpeur " +
                          " <br/> au niveau << FACTURATION >> , il n'existe pas de chef service active . ");
                        }                       
                    }
                }                    
            }
           

            var HeadJournaliste = await _context.Users.FirstOrDefaultAsync(_ => _.Id == demande.UserId);
            User? HeadPhotographe = null;

            if (demande?.UserPhotoId != null)
            { 
                 HeadPhotographe = await _context.Users.FirstOrDefaultAsync(_ => _.Id == demande.UserPhotoId);
            }

           
            if (demande?.Task == "PLANIFICATION DE JOURNALISTE") // --- Modifier Eric 26/06/2024
            {

                string listeAdressAdmin = _configuration.GetValue<string>("ParametresCMEDIA:MailAdmin");
                var demandeur = _context.Demandeurs.FirstOrDefault(v=>v.Id == demande.DemandeurId && v.Status == true);



                _emailService.SendEmail(HeadJournaliste?.Email, "C-MEDIA (COUVERTURE MEDIATIQUE) ", "Bonjour M. / Mme " + HeadJournaliste?.Name + "," +
                    " <br /> Une demande de couverture médiatique N° " + demande?.Identifiant + " a été affectée à votre service");


               if( demandeur != null)  // --- Modifier Eric 26/06/2024
                {
                    _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE) ", "Bonjour M. / Mme " + demandeur.Name + "," +
                  " <br /> nous avons bien reçu votre demande de reportage." +
                  "<br /> le journaliste " + HeadJournaliste?.Name +  "au contact " + HeadJournaliste?.Phone + "se chargera de traiter votre requête.");
                }
                else
                {
                    foreach (var item in listeAdressAdmin.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        _emailService.SendEmail(item.Trim(), "C-MEDIA (COUVERTURE MEDIATIQUE) Erreur", "Bonjour Developpeur " +
                      " <br/> au niveau << PLANIFICATION DE JOURNALISTE >> ,  il n'existe pas de demandeur pour la couverture médiatique N° : " + demande.Identifiant + ".");
                    }
                }      
            }
            else if (demande?.Task == "PLANIFICATION DE PHOTOGRAPHE") // --- Modifier Eric 26/06/2024
            {
                if (HeadPhotographe != null)
                {
                 _emailService.SendEmail(HeadPhotographe?.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme " + HeadPhotographe?.Name + "," +
                                    " <br /> Une demande de couverture médiatique N° " + demande?.Identifiant + " a été affectée à votre service");
                }
               
                
                if (HeadJournaliste != null) await this.sendMail(HeadJournaliste.ServiceId, demande);
                if (HeadPhotographe == null)
                {
                     taskId = await this.GetTask(factory, demande, "id");
                    await this.CompleteTask(factory, taskId);

                     state = await this.GetTask(factory, demande, "name");
                    if (state != null && state != String.Empty) demande.Task = state;

                    _context.Entry(demande).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
            }
            else if (demande?.Task == "RAPPORT DE COUVERTURE")
            {
                if (HeadPhotographe != null) await this.sendMail(HeadPhotographe.ServiceId, demande);
            }




            return NoContent();
        }

        // POST: api/Demande
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Demande>> PostDemande(FormBodyDemande formBody, [FromServices] IHttpClientFactory factory)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes'  is null.");

            // Utilisateur Connecte
            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            Demande demande = formBody.Demande;

            // Compte les elements de la BD
            int count = await _context.Demandes.CountAsync();

            // Information de la demande
            //demande.Identifiant = "CM" + "" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "" + (count + 1);
            demande.Identifiant = "CM" + "" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "" + string.Format("{0:000000000}", (count + 1)).TrimEnd();
            demande.UserAttachId = user.Id;
            demande.UserAttachType = "Admin";

            demande.ProcessId = await this.StartProcessInstance(factory, demande);
            demande.Task = await this.GetTask(factory, demande, "name");

            _context.Demandes.Add(demande);
            await _context.SaveChangesAsync();

            if(formBody.Files.Count > 0) await this.CreateFile(formBody.Files, demande);

            if(demande.Demandeur != null) // --- Modifier Eric 26/06/2024
            {
                Demandeur demandeur = demande.Demandeur;
                _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme " + demandeur.Name + "," +
                    " <br /> Votre demande de couverture médiatique N° " + demande.Identifiant + " a été effectuée avec succès.");
            }

            return CreatedAtAction("GetDemande", new { id = demande.Id }, demande);
        }

        // POST: api/DemandeComplete
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost("Complete")]
        public async Task<ActionResult<Demande>> PostDemandeComplete(FormBodyDemande formBody, [FromServices] IHttpClientFactory factory)
        {
            if (_context.Demandes == null) return Problem("Entity set 'CouvMediatContext.Demandes'  is null.");

            // Compte les elements de la BD
            int count = await _context.Demandes.CountAsync();

            // Utilisateur Connecte
            var userEmail = User?.Identity?.Name;
            User? user = _context.Users?.FirstOrDefault(e => e.Email == userEmail);
            if (user == null) return NoContent();

            Demande demande = formBody.Demande;

            // Information de la demande
            //demande.Identifiant = "CM" + "" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "" + (count + 1);
            demande.Identifiant = "CM" + "" + DateTime.UtcNow.Year + "" + DateTime.UtcNow.Month + "" + string.Format("{0:000000000}", (count + 1)).TrimEnd();
            demande.UserAttachId = user.Id;
            demande.UserAttachType = "Admin";

            demande.ProcessId = await this.StartProcessInstance(factory, demande);
            string taskId = await this.GetTask(factory, demande, "id");
            await this.CompleteTask(factory, taskId);
            string state = await this.GetTask(factory, demande, "name");
            if(state != null && state != String.Empty) demande.Task = state;

            _context.Demandes.Add(demande);
            await _context.SaveChangesAsync();

            if (formBody.Files.Count > 0) await this.CreateFile(formBody.Files, demande);

            if (demande.Demandeur != null) // --- Modifier Eric 26/06/2024
            {
                Demandeur demandeur = demande.Demandeur;
                _emailService.SendEmail(demandeur.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme " + demandeur.Name + "," +
                    " <br /> Votre demande de couverture médiatique N° " + demande.Identifiant + " a été effectuée avec succès.");
            }

            return CreatedAtAction("GetDemande", new { id = demande.Id }, demande);
        }

        // DELETE: api/Demande/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDemande(int id, [FromServices] IHttpClientFactory factory)
        {
            if (_context.Demandes == null) return NotFound();

            // Http Client
            HttpClient client = factory.CreateClient("camunda");

            var demande = await _context.Demandes.FindAsync(id);
            if (demande == null) return NotFound();

            // Envoie a camunda
            using var httpResponseMessage = await client.DeleteAsync($"process-instance/{demande.ProcessId}");
            httpResponseMessage.EnsureSuccessStatusCode();

            demande.DeletedAt = DateTime.UtcNow;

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



        // CREATE FILE
        private async Task<ActionResult<String>> CreateFile(List<string> files, Demande demande)
        {
            if (_context.Files == null) return Problem("Entity set 'CouvMediatContext.Files'  is null.");

            foreach(string doc in files)
            {

                // Read file base64
                string[] base64Doc = doc.Split(";base64,");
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
                    Page = null,
                    ParutionAt = null,
                    DemandeId = demande.Id
                };

                // Enregistrement du fichier
                _context.Files.Add(mFile);

                await _context.SaveChangesAsync();
            }

            return String.Empty;
        }

        private async Task<string> StartProcessInstance(IHttpClientFactory factory, Demande demande)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            Channel? channel = _context.Channels?.FirstOrDefault(c => c.Id == demande.ChannelId);
            Demandeur? demandeur = _context.Demandeurs?.FirstOrDefault(c => c.Id == demande.DemandeurId);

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
                                value = channel?.Name,
                                type = "String"
                            },
                            Identifiant = new
                            {
                                value = demande.Identifiant,
                                type = "String"
                            },
                            Demandeur = new
                            {
                                value = demandeur?.Name,
                                type = "String"
                            },
                            IsConforme = new
                            {
                                value = demande.IsConforme,
                                type = "Boolean"
                            },
                            IsRealiser = new
                            {
                                value = demande.IsRealiser,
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
                            },
                            ServiceId = new
                            {
                                value = demande.User?.ServiceId,
                                type = "Integer"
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

        private async Task<string> UpdateProcessInstance(IHttpClientFactory factory, Demande demande)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            int? ServiceId = null;
            Channel? channel = _context.Channels?.FirstOrDefault(c => c.Id == demande.ChannelId);
            Demandeur? demandeur = _context.Demandeurs?.FirstOrDefault(c => c.Id == demande.DemandeurId);

            if (demande.UserId != null) { 
                ServiceId = _context.Users?.FirstOrDefault(c => c.Id == demande.UserId)?.ServiceId;
            }  

            HttpContent httpContent = new StringContent(
                JsonSerializer.Serialize(
                    new
                    {
                        modifications = new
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
                                value = channel?.Name,
                                type = "String"
                            },
                            Identifiant = new
                            {
                                value = demande.Identifiant,
                                type = "String"
                            },
                            Demandeur = new
                            {
                                value = demandeur?.Name,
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
                            IsRealiser = new
                            {
                                value = demande.IsRealiser,
                                type = "Boolean"
                            },
                            IsReaffectation = new
                            {
                                value = demande.IsReaffectation,
                                type = "Boolean"
                            },
                            ServiceId = new
                            {
                                value = ServiceId,
                                type = "Integer"
                            }
                        }
                    }
                ),
                Encoding.UTF8,
                Application.Json
            );

            HttpResponse = await client.PostAsync($"process-instance/{demande.ProcessId}/variables", httpContent);
            HttpResponse.EnsureSuccessStatusCode();
            if (HttpResponse.IsSuccessStatusCode)
            {
                //var content = await HttpResponse.Content.ReadAsStringAsync();
                //JObject obj = JObject.Parse(content);
            }

            return String.Empty;
        }

        private async Task<string> GetTask(IHttpClientFactory factory, Demande demande, string field)
        {
            HttpResponseMessage HttpResponse = new HttpResponseMessage();
            HttpClient client = factory.CreateClient("camunda");

            HttpResponse = await client.GetAsync($"task?processInstanceId={demande.ProcessId}");
            HttpResponse.EnsureSuccessStatusCode();

            if (HttpResponse.IsSuccessStatusCode)
            {
                var content = await HttpResponse.Content.ReadAsStringAsync();
                var dataObj = Newtonsoft.Json.JsonConvert.DeserializeObject(content);

                if (dataObj != null)
                {
                    JArray? data = (JArray)dataObj;
                    //if (data.Count() > 0) Console.WriteLine(data[0][field]); //return data[0][field];
                    if (data.Count() > 0) return data[0][field].ToString();
                }

                return String.Empty;
            }

            return String.Empty;
        }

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
    
        private async Task sendMail(int serviceId, Demande demande)
        {
            List<Planification> planifications = await _context.Planifications.Where(_ => _.DemandeId == demande.Id).Where(_ => _.DeletedAt == null).ToListAsync();
            foreach (Planification planification in planifications)
            {
                var user = _context.Users.Where(_ => _.Id == planification.UserId).Where(_ => _.ServiceId == serviceId).FirstOrDefault();
                if (user != null) // --- Modifier Eric 26/06/2024
                {
                    _emailService.SendEmail(user.Email, "C-MEDIA (COUVERTURE MEDIATIQUE)", "Bonjour M. / Mme " + user.Name + "," +
                        " <br /> Vous avez été affecté(e) à une demande de couverture médiatique N° " + demande?.Identifiant + " sur la période " + planification.StartAt + " au " + planification.EndAt + "<br/>" +
                        "<a href=\"http://cmedia.fratmat.info:4200/\">pour plus d'informations<a>."

                        );
                }
            }
        }
    } 
}
