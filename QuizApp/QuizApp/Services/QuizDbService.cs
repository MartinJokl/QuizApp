

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuizApp.Client.Dtos;
using QuizApp.Data;
using QuizApp.Dtos;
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
    public async Task<QuizWithEverythingDto?> GetQuiz(int id)
    {
        QuizWithEverythingDto[] quiz = await _context.Quiz
            .Where(quiz => quiz.Id == id)
            .Join(
                _context.Users,
                quiz => quiz.OwnerID,
                user => user.Id,
                (quiz, user) => new
                {
                    quiz.Id,
                    quiz.Name,
                    CreatorName = user.UserName,
                    CreatorId = user.Id
                }
            )
            .GroupJoin(
                _context.Question,
                quiz => quiz.Id,
                question => question.QuizId,
                (quiz, questions) => new QuizWithEverythingDto
                {
                    Id = quiz.Id,
                    Name = quiz.Name,
                    CreatorName = quiz.CreatorName,
                    CreatorId = quiz.CreatorId,
                    QuestionCount = questions.Count(),
                    Questions = questions
                        .Select(question => new QuestionDto
                        {
                            Prompt = question.Prompt,
                            Id = question.Id,
                            TimeSeconds = question.TimeSeconds,
                            Answers = _context.Answer
                            .Where(answer => answer.QuestionId == question.Id) // TODO: make less ugly
                            .Select(answer => new AnswerDto
                            {
                                Text = answer.Text,
                                Correct = answer.Correct
                            })
                            .ToArray()
                        })
                        .ToList()
                }
            )
            .ToArrayAsync();
        
        if (quiz.Length != 1)
            return null;
        return quiz[0];
    }
    public async Task<QuizWithCreatorDto[]> GetQuizzes(string? creator = null)
    {
        var query = _context.Quiz.AsQueryable();
        if (creator is not null)
            query = query.Where(quiz => quiz.OwnerID == creator);

        var r = await query.Join(
                _context.Users,
                quiz => quiz.OwnerID,
                user => user.Id,
                (quiz, user) => new
                {
                    quiz.Id,
                    quiz.Name,
                    CreatorName = user.UserName
                }
            ).ToArrayAsync();

        var result = await query.Join(
                _context.Users,
                quiz => quiz.OwnerID,
                user => user.Id,
                (quiz, user) => new
                {
                    quiz.Id,
                    quiz.Name,
                    CreatorName = user.UserName
                }
            )
            .GroupJoin(
                _context.Question,
                quiz => quiz.Id,
                question => question.QuizId,
                (quiz, question) => new QuizWithCreatorDto
                {
                    Id = quiz.Id,
                    Name = quiz.Name,
                    CreatorName = quiz.CreatorName,
                    QuestionCount = question.Count()
                }
            )
            .ToArrayAsync();
        return result;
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
/*
        await _context.Question // vymazat stary samo se to nedeje
            .Where(question => question.QuizId == id)
            .ExecuteDeleteAsync();*/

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
            Id = question.Id ?? 0,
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