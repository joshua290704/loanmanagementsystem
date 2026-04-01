using Microsoft.EntityFrameworkCore;
using LoanManagementSystemBackend.Models;

namespace LoanManagementSystemBackend.Data
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Verification> Verifications { get; set; }
public DbSet<Feedback> Feedbacks { get; set; }

public DbSet<Help> Helps { get; set; }
        public DbSet<FeedbackQuestion> FeedbackQuestions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.IsEnabled)
                .IsRequired(false);

            modelBuilder.Entity<Loan>()
                .Property(l => l.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Customer)
                .WithMany()
                .HasForeignKey(l => l.CustomerId);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.AssignedOfficer)
                .WithMany()
                .HasForeignKey(l => l.AssignedOfficerId)
                .IsRequired(false);

            modelBuilder.Entity<Verification>()
                .Property(v => v.VerificationType)
                .HasMaxLength(20)
                .HasDefaultValue("Loan");

            modelBuilder.Entity<Verification>()
                .HasOne(v => v.Loan)
                .WithMany()
                .HasForeignKey(v => v.LoanId);

            modelBuilder.Entity<Verification>()
                .HasOne(v => v.Officer)
                .WithMany()
                .HasForeignKey(v => v.OfficerId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId);

            modelBuilder.Entity<Help>()
                .ToTable("Helps");

            modelBuilder.Entity<FeedbackQuestion>()
                .HasKey(fq => fq.Id);

        }
    }
}
