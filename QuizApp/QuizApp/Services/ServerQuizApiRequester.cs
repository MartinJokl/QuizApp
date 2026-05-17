
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using QuizApp.Client.Dtos;
using QuizApp.Client.Services;
using QuizApp.Models;

namespace QuizApp.Services;

class ServerQuizApiRequester(AuthenticationStateProvider authenticationStateProvider, QuizDbService quizDbService) : IQuizApiRequester
{
    private readonly QuizDbService _quizDbService = quizDbService;
    private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;
    public async Task<(bool success, int id)> PostQuiz(QuizDto newQuiz)
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        Quiz? quiz = await _quizDbService.CreateQuiz(user, newQuiz);
        if (quiz is null)
            return (false, -1);
        
        return (true, quiz.Id);
    }
}