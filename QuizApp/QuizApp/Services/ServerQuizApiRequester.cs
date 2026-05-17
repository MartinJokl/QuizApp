
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using QuizApp.Client.Dtos;
using QuizApp.Client.Services;
using QuizApp.Dtos;
using QuizApp.Models;

namespace QuizApp.Services;

class ServerQuizApiRequester(AuthenticationStateProvider authenticationStateProvider, QuizDbService quizDbService) : IQuizApiRequester
{
    private readonly QuizDbService _quizDbService = quizDbService;
    private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;

    public async Task<QuizDto?> GetQuiz(int id)
    {
        QuizWithEverythingDto? quizWithEverything = await _quizDbService.GetQuiz(id);
        if (quizWithEverything is null)
            return null;
        
        return new QuizDto
        {
            Name = quizWithEverything.Name,
            Questions = quizWithEverything.Questions
        };
    }

    public async Task<(bool success, int id)> PostQuiz(QuizDto newQuiz)
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        Quiz? quiz = await _quizDbService.CreateQuiz(user, newQuiz);
        if (quiz is null)
            return (false, -1);
        
        return (true, quiz.Id);
    }

    public async Task<bool> UpdateQuiz(QuizDto newQuiz, int id)
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        Quiz? quiz = await _quizDbService.UpdateQuiz(user, newQuiz, id);
        if (quiz is null)
            return false;

        return true;
    }
}