namespace QuizApp.Client.Dtos;

public class QuizDto
{
    public string? Name { get; set; }

    public List<QuestionDto> Questions { get; set; } = [];
}