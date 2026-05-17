using System.Net;
using System.Net.Http.Json;
using QuizApp.Client.Dtos;

namespace QuizApp.Client.Services;

public class ClientQuizApiRequester(HttpClient httpClient) : IQuizApiRequester
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<QuizDto?> GetQuiz(int id)
    {
        QuizDto? quiz = await _httpClient.GetFromJsonAsync<QuizDto>($"/api/quiz/{id}");
        return quiz;
    }

    public async Task<(bool success, int id)> PostQuiz(QuizDto newQuiz)
    {
        HttpResponseMessage? response = await _httpClient.PostAsJsonAsync("/api/quiz", newQuiz);
        QuizWithIdDto? quiz = await response.Content.ReadFromJsonAsync<QuizWithIdDto>();
        if (quiz is null)
            return (false, -1);

        return (response.IsSuccessStatusCode, quiz.Id);
    }

    public async Task<bool> UpdateQuiz(QuizDto updatedQuiz, int id)
    {
        HttpResponseMessage? response = await _httpClient.PutAsJsonAsync("/api/quiz", updatedQuiz);
        if (!response.IsSuccessStatusCode)
            return false;

        return response.StatusCode == HttpStatusCode.Created;
    }
}   