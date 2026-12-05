using HelpDesk.API.Domain.Entities;
using HelpDesk.API.Domain.Value_Objects;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.API.Infrastructure.Repository
{
    public class HelpDeskDbContext : DbContext
    {
        public DbSet<User> User { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) :base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(builder =>
            {
                builder.HasKey(p => p.Id);
                builder.Property(p => p.FirstName).IsRequired().HasMaxLength(50);
                builder.Property(p => p.LastName).IsRequired().HasMaxLength(50);
                builder.Property(p => p.PasswordHash).IsRequired();
                builder.Property(p => p.Role).HasConversion<string>().IsRequired();
                builder.Property(p => p.EmailAddress).HasConversion(v => v.Value, v => Email.Create(v)).IsRequired();
            });
            modelBuilder.Entity<Ticket>(builder =>
                {
                    builder.HasKey(p => p.Id);
                    builder.Property(p => p.Priority).HasConversion<string>().IsRequired();
                    builder.Property(p => p.Description).HasMaxLength(100).IsRequired();
                    builder.Property(p => p.CreatorId).IsRequired();

                    builder.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(p => p.CreatorId)
                    .OnDelete(DeleteBehavior.Restrict);

                    builder.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(p => p.AgentId)
                    .OnDelete(DeleteBehavior.SetNull);
                });
        }
    }
}
