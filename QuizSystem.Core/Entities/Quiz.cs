using QuizSystem.Core.Interfaces;

namespace QuizSystem.Core.Entities;

public class Quiz : IQuiz
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    public List<Question> Questions { get; set; } = new();
}
