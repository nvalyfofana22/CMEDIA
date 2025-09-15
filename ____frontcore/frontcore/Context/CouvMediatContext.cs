using frontcore.Models;
using Microsoft.EntityFrameworkCore;
using MAction = frontcore.Models.Action;
using MFile = frontcore.Models.File;

namespace frontcore.Context
{
    public class CouvMediatContext : DbContext
    {
        public CouvMediatContext(DbContextOptions<CouvMediatContext> options) : base(options)
        { }

        public DbSet<Demandeur>? Demandeurs { get; set; }
        public DbSet<Demande>? Demandes { get; set; }
        public DbSet<Channel>? Channels { get; set; }
        public DbSet<Contactus>? Contactus { get; set; }
        public DbSet<Activite>? Activites { get; set; }
        public DbSet<Organisation>? Organisations { get; set; }
        public DbSet<MFile>? Files { get; set; }
        public DbSet<Comment>? Comments { get; set; }
        public DbSet<MAction>? Actions { get; set; }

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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Demandeur>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Login).IsUnique();
            });

            builder.Entity<Organisation>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
            });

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
    }
}
