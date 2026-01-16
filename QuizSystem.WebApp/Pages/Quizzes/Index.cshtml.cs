using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuizSystem.Core.Entities;
using QuizSystem.Data;

namespace QuizSystem.WebApp.Pages.Quizzes;

public class IndexModel : PageModel
{
    private readonly QuizDbContext _db;

    public List<Quiz> Quizzes { get; set; } = new();

    public IndexModel(QuizDbContext db)
    {
        _db = db;
    }

    // async/await (wymóg)
    public async Task OnGetAsync()
    {
        Quizzes = await _db.Quizzes
            .AsNoTracking()
            .OrderBy(q => q.Title)
            .ToListAsync();
    }
}
