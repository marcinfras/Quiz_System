using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuizSystem.Core.Entities;
using QuizSystem.Data;

namespace QuizSystem.WebApp.Pages;

public class SolveQuizModel : PageModel
{
    private readonly QuizDbContext _db;

    public Quiz? Quiz { get; set; }

    public int? Score { get; set; }
    public int Total { get; set; }

    public SolveQuizModel(QuizDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Quiz = await LoadQuizAsync(id);
        if (Quiz is null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Quiz = await LoadQuizAsync(id);
        if (Quiz is null) return NotFound();

        Total = Quiz.Questions.Count;
        Score = 0;

        foreach (var q in Quiz.Questions)
        {
            var key = $"q_{q.Id}";
            var value = Request.Form[key].ToString();

            if (int.TryParse(value, out var answerId))
            {
                var correct = q.Answers.Any(a => a.Id == answerId && a.IsCorrect);
                if (correct) Score++;
            }
        }

        return Page();
    }

    private Task<Quiz?> LoadQuizAsync(int id)
    {
        return _db.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);
    }
}
