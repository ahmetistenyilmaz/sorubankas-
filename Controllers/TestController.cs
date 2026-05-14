using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruBankasi.Data;
using SoruBankasi.Models;
using SoruBankasi.Models.ViewModels;

namespace SoruBankasi.Controllers;

[Authorize]
public class TestController : Controller
{
    private readonly ApplicationDbContext _context;

    public TestController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> BySubject(int id)
    {
        var subject = await _context.Subjects
            .Include(s => s.Tests)
            .ThenInclude(t => t.Questions)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subject == null) return NotFound();
        return View(subject);
    }

    public async Task<IActionResult> Start(int id)
    {
        var test = await _context.Tests
            .Include(t => t.Subject)
            .Include(t => t.Questions)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test == null) return NotFound();
        return View(test);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int testId, IFormCollection form)
    {
        var test = await _context.Tests
            .Include(t => t.Subject)
            .Include(t => t.Questions)
            .FirstOrDefaultAsync(t => t.Id == testId);

        if (test == null) return NotFound();

        var questionResults = test.Questions.Select(q =>
        {
            var selected = form[$"answer_{q.Id}"].ToString();
            return new QuestionResultItem
            {
                Content        = q.Content,
                OptionA        = q.OptionA,
                OptionB        = q.OptionB,
                OptionC        = q.OptionC,
                OptionD        = q.OptionD,
                SelectedOption = selected,
                CorrectOption  = q.CorrectOption,
                IsCorrect      = !string.IsNullOrEmpty(selected) && selected == q.CorrectOption
            };
        }).ToList();

        int correct = questionResults.Count(r => r.IsCorrect);
        int total   = questionResults.Count;

        var attempt = new TestAttempt
        {
            UserId       = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
            TestId       = testId,
            CorrectCount = correct,
            TotalCount   = total,
            Percentage   = total > 0 ? (int)Math.Round((double)correct / total * 100) : 0,
            TakenAt      = DateTime.UtcNow
        };
        _context.TestAttempts.Add(attempt);
        await _context.SaveChangesAsync();

        var result = new TestResultViewModel
        {
            TestName    = test.Name,
            SubjectName = test.Subject.Name,
            SubjectId   = test.SubjectId,
            Results     = questionResults
        };

        return View("Result", result);
    }

    public async Task<IActionResult> History()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var attempts = await _context.TestAttempts
            .Include(a => a.Test)
            .ThenInclude(t => t.Subject)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.TakenAt)
            .ToListAsync();

        return View(attempts);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAttempt(int id)
    {
        var userId  = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var attempt = await _context.TestAttempts
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        if (attempt != null)
        {
            _context.TestAttempts.Remove(attempt);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(History));
    }
}
