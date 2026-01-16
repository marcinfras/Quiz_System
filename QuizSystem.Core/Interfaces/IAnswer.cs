namespace QuizSystem.Core.Interfaces;

public interface IAnswer
{
    int Id { get; set; }
    string Text { get; set; }
    bool IsCorrect { get; set; }
}
