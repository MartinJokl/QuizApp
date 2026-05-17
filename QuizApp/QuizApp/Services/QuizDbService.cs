

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuizApp.Client.Dtos;
using QuizApp.Data;
using QuizApp.Models;

namespace QuizApp.Services;

public class QuizDbService(ApplicationDbContext context)
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Quiz?> CreateQuiz(ClaimsPrincipal user, QuizDto newQuiz)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
        {
            return null;
        }

        Quiz quiz = new()
        {
            OwnerID = userId,
            Name = newQuiz.Name,
            Questions = [.. newQuiz.Questions.Select(question => new Question
            {
                Prompt = question.Prompt,
                TimeSeconds = question.TimeSeconds,
                Answers = [.. question.Answers
                .Where(answer => answer.Text is not null)
                .Select(answer => new Answer
                {
                    Text = answer.Text,
                    Correct = answer.Correct
                })]
            })]
        };
        _context.Quiz.Add(quiz);
        await _context.SaveChangesAsync();
        return quiz;
    }
    public async Task<Quiz?> GetQuiz(int id)
    {
        return await _context.Quiz.FindAsync(id);
    }
    public async Task<Quiz[]> GetQuizzes()
    {
        return await _context.Quiz.ToArrayAsync();
    }
    public async Task<bool> DeleteQuiz(ClaimsPrincipal user, int id)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
        {
            return false;
        }

        var quiz = await _context.Quiz.FindAsync(id);
        if (quiz == null)
        {
            return false;
        }

        _context.Quiz.Remove(quiz);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Quiz?> UpdateQuiz(ClaimsPrincipal user, QuizDto newQuiz, int id)
    {
        string? userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (user.Identity is null || !user.Identity.IsAuthenticated || userId is null)
        {
            return null;
        }

        Quiz? quiz = await _context.Quiz.FindAsync(id);
        if (quiz is null)
            return null;
        if (quiz.OwnerID != userId)
            return null;

        quiz.Name = newQuiz.Name;
        quiz.Questions = [.. newQuiz.Questions.Select(question => new Question
        {
            Prompt = question.Prompt,
            TimeSeconds = question.TimeSeconds,
            Answers = [.. question.Answers
            .Where(answer => answer.Text is not null)
            .Select(answer => new Answer
            {
                Text = answer.Text,
                Correct = answer.Correct
            })]
        })];

        await _context.SaveChangesAsync();

        return quiz;
    }

}