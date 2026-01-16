using QuizSystem.Core.Interfaces;

namespace QuizSystem.Core.Entities;

public class Answer : IAnswer
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public int QuestionId { get; set; }
    public Question? Question { get; set; }
}
