using System.Windows;
using QuizSystem.Core.Entities;
using QuizSystem.Data;

namespace QuizSystem.WpfApp;

public partial class MainWindow : Window
{
    public List<Quiz> Quizzes { get; set; } = new();

    public MainWindow()
    {
        InitializeComponent();

        using var db = new QuizDbContext();
        db.Database.EnsureCreated();

        Quizzes = db.Quizzes.ToList();

        DataContext = this;
    }
}
