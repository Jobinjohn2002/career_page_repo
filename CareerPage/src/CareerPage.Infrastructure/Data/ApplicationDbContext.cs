using Microsoft.EntityFrameworkCore;
using CareerPage.Core.Entities;

namespace CareerPage.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<VerificationCode> VerificationCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>().HasKey(j => j.Id);
            modelBuilder.Entity<Candidate>().HasKey(c => c.Id);
            modelBuilder.Entity<Candidate>().HasIndex(c => c.Email).IsUnique();
            modelBuilder.Entity<VerificationCode>().HasKey(v => v.Id);
        }
    }
}