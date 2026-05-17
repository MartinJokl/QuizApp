using System.Net;
using System.Net.Http.Json;
using QuizApp.Client.Dtos;

namespace QuizApp.Client.Services;

public class ClientQuizApiRequester(HttpClient httpClient) : IQuizApiRequester
{
    private readonly HttpClient _httpClient = httpClient;
    public async Task<(bool success, int id)> PostQuiz(QuizDto newQuiz)
    {
        HttpResponseMessage? response = await _httpClient.PostAsJsonAsync("/api/quiz", newQuiz);
        QuizWithIdDto? quiz = await response.Content.ReadFromJsonAsync<QuizWithIdDto>();
        if (quiz is null)
            return (false, -1);

        return (response.StatusCode == HttpStatusCode.Created, quiz.Id);
    }
}   