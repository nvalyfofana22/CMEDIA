using backcore.Context;
using backcore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;

namespace backcore.Controllers
{
    public class MonthData
    {
        public int Key { get; set; }
        public string Name { get; set; } = String.Empty;
        public int Value { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly CouvMediatContext _context;

        public DashboardController(CouvMediatContext context)
        {
            _context = context;
        }

        private List<MonthData> InnitMonthData(List<MonthData> monthData) 
        { 
            monthData.Add(new MonthData{ Key=1, Name="Janvier", Value=0 });
            monthData.Add(new MonthData{ Key=2, Name="Fevrier", Value=0 });
            monthData.Add(new MonthData{ Key=3, Name="Mars", Value=0 });
            monthData.Add(new MonthData{ Key=4, Name="Avril", Value=0 });
            monthData.Add(new MonthData{ Key=5, Name="Mai", Value=0 });
            monthData.Add(new MonthData{ Key=6, Name="Juin", Value=0 });
            monthData.Add(new MonthData{ Key=7, Name="Juillet", Value=0 });
            monthData.Add(new MonthData{ Key=8, Name="Aout", Value=0 });
            monthData.Add(new MonthData{ Key=9, Name="Septembre", Value=0 });
            monthData.Add(new MonthData{ Key=10, Name="Octobre", Value=0 });
            monthData.Add(new MonthData{ Key=11, Name="Novembre", Value=0 });
            monthData.Add(new MonthData{ Key=12, Name="Decembre", Value=0 });

            return monthData;
        }


        [HttpGet("AnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT (YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }

        
        [HttpGet("AnneePrecedente")]
        public ActionResult<IEnumerable<int>> GetAnneePrecedente()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT (YEAR(GETDATE()) -1 )";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }

        
        [HttpGet("AnneeMoinsDeux")]
        public ActionResult<IEnumerable<int>> GetAnneeMoinsDeux()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT (YEAR(GETDATE()) - 2)";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandes")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandes()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandesParMoisAnneeEnCours")]
        public ActionResult<IEnumerable<MonthData>> NombreTotalDeDemandesParMoisAnneeEnCours()
        {
            List<MonthData> monthDatas = new List<MonthData>();
            monthDatas = this.InnitMonthData(monthDatas);

            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    foreach (MonthData monthData in monthDatas)
                    {
                        cmd.CommandText = "SELECT COUNT (*) " +
                                          "FROM dbo.Demandes WHERE (YEAR(CreatedAt) = YEAR(GETDATE()) " +
                                          "AND datepart(month, CreatedAt) = " + monthData.Key + ")";
                        var result = cmd.ExecuteScalar();
                        monthData.Value = result == null ? 0 : (int)result;
                    }
                }

                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(monthDatas);

        }


        [HttpGet("NombreTotalDeDemandesParMoisAnneePrecedente")]
        public ActionResult<IEnumerable<MonthData>> NombreTotalDeDemandesParMoisAnneePrecedente()
        {
            List<MonthData> monthDatas = new List<MonthData>();
            monthDatas = this.InnitMonthData(monthDatas);

            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    foreach (MonthData monthData in monthDatas)
                    {
                        cmd.CommandText = "SELECT COUNT (*) " +
                                          "FROM dbo.Demandes WHERE (YEAR(CreatedAt) = YEAR(GETDATE()) -1 " +
                                          "AND datepart(month, CreatedAt) = " + monthData.Key + ")";
                        var result = cmd.ExecuteScalar();
                        monthData.Value = result == null ? 0 : (int)result;
                    }
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(monthDatas);

        }


        [HttpGet("NombreTotalDeDemandesParMoisAnneeMoinsDeux")]
        public ActionResult<IEnumerable<MonthData>> NombreTotalDeDemandesParMoisAnneeMoinsDeux()
        {
            List<MonthData> monthDatas = new List<MonthData>();
            monthDatas = this.InnitMonthData(monthDatas);

            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    foreach (MonthData monthData in monthDatas)
                    {
                        cmd.CommandText = "SELECT COUNT (*) " +
                                          "FROM dbo.Demandes WHERE (YEAR(CreatedAt) = YEAR(GETDATE()) -2" +
                                          "AND datepart(month, CreatedAt) = " + monthData.Key + ")";
                        var result = cmd.ExecuteScalar();
                        monthData.Value = result == null ? 0 : (int)result;
                    }
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(monthDatas);

        }

        
        [HttpGet("NombreTotalDeDemandesAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandesAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreDeDemandes FROM dbo.Demandes WHERE (YEAR(CreatedAt) = YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandeurs")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandeurs()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandeurs";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandeursAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandeursAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandeurs WHERE (YEAR(CreatedAt) = YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandeursMoisEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandeursMoisEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandeurs WHERE (MONTH(CreatedAt) = MONTH(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDeDemandeursParMoisAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDeDemandeursParMoisAnneeEnCours()
        {
            List<MonthData> monthDatas = new List<MonthData>();
            monthDatas = this.InnitMonthData(monthDatas);

            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    foreach (MonthData monthData in monthDatas)
                    {
                        cmd.CommandText = "SELECT COUNT (*)" +
                            "FROM dbo.Demandeurs " +
                            "WHERE (YEAR(CreatedAt) = YEAR(GETDATE()) AND datepart(month, CreatedAt) = " + monthData.Key + ")";
                        var result = cmd.ExecuteScalar();
                        monthData.Value = result == null ? 0 : (int)result;
                    }
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(monthDatas);

        }

        [HttpGet("NombreTotalDemandesCompteRendu")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesCompteRendu()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 0)";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesCompteRenduAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesCompteRenduAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 0) AND (YEAR(CreatedAt) = YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesCompteRenduMoisEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesCompteRenduMoisEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 0) AND (MONTH(CreatedAt) = MONTH(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesMoisEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesMoisEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreDeDemandes FROM dbo.Demandes WHERE (MONTH(CreatedAt) = MONTH(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesPublireportage")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesPublireportage()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 1)";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesPublireportageAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesPublireportageAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 1) AND (YEAR(CreatedAt) = YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalDemandesPublireportageMoisEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalDemandesPublireportageMoisEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Demandes WHERE (IsPubliReportage = 1) AND (MONTH(CreatedAt) = MONTH(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalOrganisations")]
        public ActionResult<IEnumerable<int>> GetNombreTotalOrganisations()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Organisations";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalOrganisationsAnneeEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalOrganisationsAnneeEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Organisations WHERE (YEAR(CreatedAt) = YEAR(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(total);
        }


        [HttpGet("NombreTotalOrganisationsMoisEnCours")]
        public ActionResult<IEnumerable<int>> GetNombreTotalOrganisationsMoisEnCours()
        {
            int total = 0;
            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    cmd.CommandText = "SELECT COUNT(Id) AS NombreTotal FROM dbo.Organisations WHERE (MONTH(CreatedAt) = MONTH(GETDATE()))";
                    var result = cmd.ExecuteScalar();
                    total = result == null ? 0 : (int)result;
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }
            return Ok(total);
        }


        [HttpGet("NombreTotalOrganisationsParMoisAnneeEnCours")]
        public ActionResult<IEnumerable<MonthData>> GetNombreTotalOrganisationsParMoisAnneeEnCours()
        {
            List<MonthData> monthDatas = new List<MonthData>();
            monthDatas = this.InnitMonthData(monthDatas);

            using (var cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd?.Connection?.Open();

                try
                {
                    foreach (MonthData monthData in monthDatas)
                    {
                        cmd.CommandText = "SELECT COUNT (*)" +
                            "FROM dbo.Organisations " +
                            "WHERE (YEAR(CreatedAt) = YEAR(GETDATE()) AND datepart(month, CreatedAt) = " + monthData.Key + ")";
                        var result = cmd.ExecuteScalar();
                        monthData.Value = result == null ? 0 : (int)result;
                    }                    
                }
                finally
                {
                    cmd?.Connection?.Close();
                }
            }

            return Ok(monthDatas);
        }
    }
}
