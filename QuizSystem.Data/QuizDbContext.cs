using Microsoft.EntityFrameworkCore;
using QuizSystem.Core.Entities;

namespace QuizSystem.Data;

public class QuizDbContext : DbContext
{
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(
             Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
             "QuizSystem",
             "quiz.db");

        Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Quiz>().HasData(
            new Quiz { Id = 1, Title = "Demo quiz" }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, QuizId = 1, Text = "Ile to jest 2 + 2?" }
        );

        modelBuilder.Entity<Answer>().HasData(
            new Answer { Id = 1, QuestionId = 1, Text = "3", IsCorrect = false },
            new Answer { Id = 2, QuestionId = 1, Text = "4", IsCorrect = true },
            new Answer { Id = 3, QuestionId = 1, Text = "5", IsCorrect = false }
        );
    }
}
