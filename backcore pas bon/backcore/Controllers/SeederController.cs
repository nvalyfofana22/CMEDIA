using backcore.Context;
using backcore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Office.Interop.Excel;
using Range = Microsoft.Office.Interop.Excel.Range;

namespace backcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeederController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public SeederController(CouvMediatContext context)
        {
            _context = context;
        }

        // GET: api/Seeder
        [HttpGet]
        public void SeedData()
        {
            if (_context.Users == null) return;
            if (_context.Users.Any()) return;

            // CHANNEL
            var Channels = new Channel[]
            {
                new Channel { Name = "Site Web", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now},
                new Channel { Name = "Courrier", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now},
                new Channel { Name = "Appel Telephonique", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };
            _context.Channels?.AddRange(Channels);
            _context.SaveChanges();

            // FONCTION
            var Fonctions = new Fonction[]
            {
                new Fonction { Name = "Admin", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };
            _context.Fonctions?.AddRange(Fonctions);
            _context.SaveChanges();

            // SERVICE
            var Services = new Service[]
            {
                new Service { Name = "DSI", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };
            _context.Services?.AddRange(Services);
            _context.SaveChanges();

            // ROLES
            var Roles = new Role[]
            {
                new Role { Name = "Super Admin", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Role { Name = "Par Defaut", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };
            _context.Roles?.AddRange(Roles);
            _context.SaveChanges();

            // USER
            var Users = new User[]
            {
                new User {
                    Name = "Admin Frat Mat", FonctionId = 1, ServiceId = 1,
                    Login = "@dminFr@tM@t", Email="adminfratmat@gmail.com", Password = BCrypt.Net.BCrypt.HashPassword("@dminFr@tM@t"),
                    Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now
                }
            };
            _context.Users?.AddRange(Users);
            _context.SaveChanges();

            //PERMISSIONS
            var Permissions = new Permission[]
            {
                new Permission { Name = "Nouvelle Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Analyse Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Validation Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Facturation Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Planification Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Cloture Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Photographe Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Rapport Couverture Demande", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Panier", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Historiques", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Tracabilites", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Utilisateurs", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Utilisateur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Utilisateur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Utilisateur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Utilisateur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Roles", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Role", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Role", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Role", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Role", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Services", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Service", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Service", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Service", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Service", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Secteurs Activites", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Secteur Activite", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Secteur Activite", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Secteur Activite", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Secteur Activite", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Cannals", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Cannal", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Cannal", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Cannal", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Cannal", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Types", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Type", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Type", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Type", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Type", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Fonctions", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Fonction", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Fonction", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Fonction", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Fonction", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Organisations", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Organisation", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Organisation", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Organisation", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Organisation", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Demandeurs", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Demandeur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Demandeur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Demandeur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Demandeur", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Liste Commentaires", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Creer Commentaire", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Modifier Commentaire", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Details Commentaire", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Permission { Name = "Supprimer Commentaire", Status = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            };
            _context.Permissions?.AddRange(Permissions);
            _context.SaveChanges();

            /// LIAISON DES DONNES ///

            Role? role = _context.Roles?.FirstOrDefault(r => r.Id == 1);
            if (role == null) return;

            List<Permission>? permissions = _context.Permissions?.ToList();
            if (permissions == null) return;

            User? user = _context.Users?.FirstOrDefault(u => u.Id == 1);
            if (user == null) return;

            _context.Entry(role).State = EntityState.Modified;
            role.Permissions.AddRange(permissions);
            _context.SaveChanges();

            _context.Entry(user).State = EntityState.Modified;
            user.Roles?.Add(role);
            _context.SaveChanges();
        }

        [HttpGet("loadService")]
        public void loadService()
        {
            Application excelApp = new Application();
            Workbook workbook = excelApp.Workbooks.Open(@"C:\Users\brice.konan\Downloads\file_user_2.xlsx");

            Worksheet worksheet = workbook.Sheets[1];

            /*int rowCount = worksheet.UsedRange.Rows.Count;
            int colCount = worksheet.UsedRange.Columns.Count;
            for (int row = 1; row <= rowCount; row++)
            {
                for (int col = 1; col <= colCount; col++)
                {
                    string cellValue = worksheet.Cells[row, col].Value.ToString();
                    Console.Write(cellValue + "\t");
                }
                Console.WriteLine();
            }*/

            List<string> liste = new List<string>();
            Range columnRange = worksheet.Range["C:C"];
            //int rowCount = columnRange.Cells.Count;
            int rowCount = worksheet.UsedRange.Rows.Count;
            for (int row = 2; row <= rowCount; row++)
            {
                liste.Add(columnRange.Cells[row].Value.ToString());
                //string cellValue = columnRange.Cells[row].Value.ToString();
                //Console.WriteLine(cellValue);
            }

            workbook.Close();
            excelApp.Quit();

            List<string> listeSansDoublons = liste.Distinct().ToList();

            foreach (string element in listeSansDoublons)
            {
                Service service = new Service { Name = element, Status = true, IsDefault = false };
                _context.Services?.Add(service);
                _context.SaveChanges();
            }
        }

        [HttpGet("loadFonction")]
        public void loadFonction()
        {
            Application excelApp = new Application();
            Workbook workbook = excelApp.Workbooks.Open(@"C:\Users\brice.konan\Downloads\file_user_2.xlsx");

            Worksheet worksheet = workbook.Sheets[1];

            List<string> liste = new List<string>();
            Range columnRange = worksheet.Range["D:D"];
            int rowCount = worksheet.UsedRange.Rows.Count;
            for (int row = 2; row <= rowCount; row++)
            {
                liste.Add(columnRange.Cells[row].Value.ToString());
            }

            workbook.Close();
            excelApp.Quit();

            List<string> listeSansDoublons = liste.Distinct().ToList();

            foreach (string element in listeSansDoublons)
            {
                Fonction fonction = new Fonction { Name = element, Status = true };
                _context.Fonctions?.Add(fonction);
                _context.SaveChanges();
            }
        }

        [HttpGet("loadUser")]
        public void loadUser()
        {
            Application excelApp = new Application();
            Workbook workbook = excelApp.Workbooks.Open(@"C:\Users\brice.konan\Downloads\file_user.xlsx");

            Worksheet worksheet = workbook.Sheets[1];

            int rowCount = worksheet.UsedRange.Rows.Count;
            int colCount = worksheet.UsedRange.Columns.Count;
            for (int row = 2; row <= rowCount; row++)
            {
                //listeUser.Add(worksheet.Cells[row, 1].Value.ToString()+" "+ worksheet.Cells[row, 2].Value.ToString());
                /*for (int col = 1; col <= colCount; col++)
                {
                    string cellValue = worksheet.Cells[row, col].Value.ToString();
                    Console.Write(cellValue + "\t");
                }*/
                //Console.WriteLine();
                string cellValueService = worksheet.Cells[row, 3].Value.ToString();
                var service = _context.Services?.Single(_ => _.Name == cellValueService);

                string cellValueFonction = worksheet.Cells[row, 4].Value.ToString();
                var fonction = _context.Fonctions?.Where(_ => _.Status == true).Single(_ => _.Name == cellValueFonction);

                User user = new User
                {
                    Name = worksheet.Cells[row, 1].Value.ToString() + " " + worksheet.Cells[row, 2].Value.ToString(),
                    FonctionId = fonction.Id,
                    ServiceId = service.Id,
                    Login = worksheet.Cells[row, 5].Value.ToString(),
                    Email = worksheet.Cells[row, 5].Value.ToString(),
                    Password = BCrypt.Net.BCrypt.HashPassword("123456789")
                };

                _context.Users?.Add(user);
                _context.SaveChanges();

                Role? role = _context.Roles?.FirstOrDefault(r => r.Name == "Par Defaut");
                _context.Entry(user).State = EntityState.Modified;
                user.Roles?.Add(role);
                _context.SaveChanges();
            }

            workbook.Close();
            excelApp.Quit();
        }

        [HttpGet("loadInsti")]
        public void loadInsti()
        {
            Application excelApp = new Application();
            Workbook workbook = excelApp.Workbooks.Open(@"C:\Users\brice.konan\Downloads\inst.xls");

            Worksheet worksheet = workbook.Sheets[1];

            List<string> liste = new List<string>();
            Range columnRange = worksheet.Range["A:A"];
            int rowCount = 416;
            for (int row = 2; row <= rowCount; row++)
            {
                liste.Add(columnRange.Cells[row].Value.ToString());
            }

            workbook.Close();
            excelApp.Quit();

            List<string> listeSansDoublons = liste.Distinct().ToList();
            int i = 0;
            foreach (string element in listeSansDoublons)
            {
                i++;
                Organisation organisation = new Organisation { Name = element, Status = true, Email = "email" + i + "@gmail.com" };
                _context.Organisations?.Add(organisation);
                _context.SaveChanges();
            }
        }

    }
}
