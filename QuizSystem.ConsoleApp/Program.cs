using Microsoft.EntityFrameworkCore;
using QuizSystem.Core.Entities;
using QuizSystem.Data;

using var db = new QuizDbContext();
db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== QUIZ SYSTEM (Console admin) ===");
    Console.WriteLine("1 - Dodaj quiz");
    Console.WriteLine("2 - Wyswietl quizy");
    Console.WriteLine("3 - Szukaj quizu (LINQ)");
    Console.WriteLine("4 - Dodaj pytanie + 3 odpowiedzi");
    Console.WriteLine("5 - Wyswietl quiz z pytaniami i odpowiedziami");
    Console.WriteLine("0 - Wyjscie");
    Console.Write("Wybor: ");

    var choice = Console.ReadLine();

    if (choice == "0") break;

    if (choice == "1")
    {
        Console.Write("Tytul quizu: ");
        var title = Console.ReadLine() ?? "";

        db.Quizzes.Add(new Quiz { Title = title });
        db.SaveChanges();
        Console.WriteLine("Dodano quiz.");
    }
    else if (choice == "2")
    {
        var quizzes = db.Quizzes.AsNoTracking().OrderBy(q => q.Id).ToList();
        if (quizzes.Count == 0)
        {
            Console.WriteLine("(Brak quizow)");
            continue;
        }

        foreach (var q in quizzes)
            Console.WriteLine($"{q.Id} - {q.Title}");
    }
    else if (choice == "3")
    {
        Console.Write("Fragment tytulu: ");
        var text = Console.ReadLine() ?? "";

        var result = db.Quizzes
            .AsNoTracking()
            .Where(q => q.Title.Contains(text))
            .OrderBy(q => q.Id)
            .ToList();

        Console.WriteLine($"Znaleziono: {result.Count}");
        foreach (var q in result)
            Console.WriteLine($"{q.Id} - {q.Title}");
    }
    else if (choice == "4")
    {
        Console.Write("Id quizu: ");
        if (!int.TryParse(Console.ReadLine(), out var quizId)) continue;

        var quiz = db.Quizzes.FirstOrDefault(q => q.Id == quizId);
        if (quiz is null)
        {
            Console.WriteLine("Nie ma takiego quizu.");
            continue;
        }

        Console.Write("Tekst pytania: ");
        var qText = Console.ReadLine() ?? "";

        var question = new Question { QuizId = quizId, Text = qText };
        db.Questions.Add(question);
        db.SaveChanges();

        Console.WriteLine("Dodaj DOKLADNIE 3 odpowiedzi:");

        for (int i = 1; i <= 3; i++)
        {
            Console.Write($"Odpowiedz {i} tekst: ");
            var aText = Console.ReadLine() ?? "";

            Console.Write($"Odpowiedz {i} poprawna? (t/n): ");
            var isCorrect = (Console.ReadLine() ?? "").Trim().ToLower() == "t";

            db.Answers.Add(new Answer
            {
                QuestionId = question.Id,
                Text = aText,
                IsCorrect = isCorrect
            });
        }

        db.SaveChanges();
        Console.WriteLine("Dodano pytanie + 3 odpowiedzi.");
    }
    else if (choice == "5")
    {
        Console.Write("Id quizu: ");
        if (!int.TryParse(Console.ReadLine(), out var quizId)) continue;

        var quiz = db.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .AsNoTracking()
            .FirstOrDefault(q => q.Id == quizId);

        if (quiz is null)
        {
            Console.WriteLine("Nie ma takiego quizu.");
            continue;
        }

        Console.WriteLine($"QUIZ: {quiz.Title}");

        if (quiz.Questions.Count == 0)
        {
            Console.WriteLine("(Brak pytan)");
            continue;
        }

        foreach (var qu in quiz.Questions)
        {
            Console.WriteLine($"  P: {qu.Text}");

            if (qu.Answers.Count == 0)
            {
                Console.WriteLine("    (Brak odpowiedzi)");
                continue;
            }

            foreach (var a in qu.Answers)
                Console.WriteLine($"    - {a.Text} {(a.IsCorrect ? "[OK]" : "")}");
        }
    }
    else
    {
        Console.WriteLine("Nieznana opcja.");
    }
}
