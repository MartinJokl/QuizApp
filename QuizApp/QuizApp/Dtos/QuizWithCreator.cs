using Microsoft.AspNetCore.SignalR;
using QuizApp.Client.Dtos;

namespace QuizApp.Dtos;

public class QuizWithCreatorDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? CreatorName { get; set; }
    public int QuestionCount { get; set; }
}