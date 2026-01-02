using Microsoft.EntityFrameworkCore;
using CandidateSystem.Models;

namespace CandidateSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Manager> Managers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<PersonalDetails> PersonalDetails { get; set; }
        public DbSet<EducationDetails> EducationDetails { get; set; }
        public DbSet<WorkExperience> WorkExperiences { get; set; }
        public DbSet<TestQuestion> TestQuestions { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<CandidateResponse> CandidateResponses { get; set; }
        public DbSet<AptiClear> AptiClear { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<TestQuestionMapping> TestQuestionMappings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed default manager
            modelBuilder.Entity<Manager>().HasData(new Manager
            {
                Id = 1,
                Username = "admin",
                Password = "adminpassword"
            });

            // Relationship: Candidate → TestResults (1-Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Candidate)
                .WithMany(c => c.TestResults)
                .HasForeignKey(tr => tr.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Candidate)
                .WithMany(c => c.TestResults)
                .HasForeignKey(tr => tr.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Test)
                .WithMany()
                .HasForeignKey(tr => tr.TestId)
                .OnDelete(DeleteBehavior.SetNull); // nullable ke liye safe
        }
    }
}
