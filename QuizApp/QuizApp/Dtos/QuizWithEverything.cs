

using QuizApp.Client.Dtos;

namespace QuizApp.Dtos;
public class QuizWithEverythingDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? CreatorName { get; set; }
    public string? CreatorId { get; set; }
    public int QuestionCount { get; set; }
    public List<QuestionDto> Questions { get; set; } = [];
}