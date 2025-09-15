using backcore.Models;
using Microsoft.EntityFrameworkCore;
using MAction = backcore.Models.Action;
using MFile = backcore.Models.File;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace backcore.Context
{
    public class CouvMediatContext : DbContext
    {
        public CouvMediatContext(DbContextOptions<CouvMediatContext> options) : base(options)
        {
        }

        public DbSet<Channel>? Channels { get; set; }
        public DbSet<Contactus>? Contactus { get; set; }
        public DbSet<Fonction>? Fonctions { get; set; }
        public DbSet<Service>? Services { get; set; }
        public DbSet<Role>? Roles { get; set; }
        public DbSet<Permission>? Permissions { get; set; }
        public DbSet<Demandeur>? Demandeurs { get; set; }
        public DbSet<Activite>? Activites { get; set; }
        public DbSet<Organisation>? Organisations { get; set; }
        public DbSet<Demande>? Demandes { get; set; }
        public DbSet<User>? Users { get; set; }
        public DbSet<MAction>? Actions { get; set; }
        public DbSet<Planification>? Planifications { get; set; }
        public DbSet<Facturation>? Facturations { get; set; }
        public DbSet<MFile>? Files { get; set; }
        public DbSet<Motif>? Motifs { get; set; }
        public DbSet<Comment>? Comments { get; set; }

        public override int SaveChanges()
        {
            AddTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void AddTimestamps()
        {
            var entities = ChangeTracker.Entries()
                .Where(x => x.Entity is Model && (x.State == EntityState.Added || x.State == EntityState.Modified));

            foreach (var entity in entities)
            {
                var now = DateTime.UtcNow; // current datetime

                if (entity.State == EntityState.Added)
                {
                    ((Model)entity.Entity).CreatedAt = now;
                }
                else
                {
                    ((Model)entity.Entity).CreatedAt = ((Model)entity.Entity).CreatedAt;
                }
                ((Model)entity.Entity).UpdatedAt = now;
            }
        }

        private void RelationShip(ModelBuilder builder)
        {
            builder.Entity<Permission>(entity => {
                entity.HasIndex(e => e.Name).IsUnique();
            });

            builder.Entity<User>(entity => {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Login).IsUnique();
            });

            builder.Entity<Demandeur>(entity => {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Login).IsUnique();
            });

            builder.Entity<Organisation>(entity => {
                entity.HasIndex(e => e.Email).IsUnique();
            });

            builder.Entity<Role>()
            .HasMany(r => r.Permissions)
            .WithMany(p => p.Roles)
            .UsingEntity<Dictionary<string, object>>(
                "PermissionRole",
                j => j
                    .HasOne<Permission>()
                    .WithMany()
                    .HasForeignKey("PermissionId")
                    .OnDelete(DeleteBehavior.NoAction),
                j => j
                    .HasOne<Role>()
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.ClientNoAction));

            builder.Entity<Role>()
            .HasMany(r => r.Users)
            .WithMany(u => u.Roles)
            .UsingEntity<Dictionary<string, object>>(
                "RoleUser",
                j => j
                    .HasOne<User>()
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.NoAction),
                j => j
                    .HasOne<Role>()
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.ClientNoAction));

            builder.Entity<Activite>()
            .HasMany(a => a.Organisations)
            .WithMany(o => o.Activites)
            .UsingEntity<Dictionary<string, object>>(
                "ActiviteOrganisation",
                j => j
                    .HasOne<Organisation>()
                    .WithMany()
                    .HasForeignKey("OrganisationId")
                    .OnDelete(DeleteBehavior.NoAction),
                j => j
                    .HasOne<Activite>()
                    .WithMany()
                    .HasForeignKey("ActiviteId")
                    .OnDelete(DeleteBehavior.ClientNoAction));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            this.RelationShip(builder);
        }
    }
}
