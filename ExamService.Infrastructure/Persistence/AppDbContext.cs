using ExamService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamService.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Choice> Choices => Set<Choice>();
    public DbSet<ExamSession> ExamSessions => Set<ExamSession>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Exam>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Title).IsRequired().HasMaxLength(200);
            b.HasMany(e => e.Questions)
             .WithOne()
             .HasForeignKey(q => q.ExamId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Question>(b =>
        {
            b.HasKey(q => q.Id);
            b.Property(q => q.Text).IsRequired().HasMaxLength(2000);
            b.HasMany(q => q.Choices)
             .WithOne()
             .HasForeignKey(c => c.QuestionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Choice>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Text).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<ExamSession>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.StudentId).IsRequired().HasMaxLength(128);
            b.HasMany(s => s.Answers)
             .WithOne()
             .HasForeignKey(a => a.ExamSessionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudentAnswer>(b =>
        {
            b.HasKey(a => a.Id);
        });
    }
}