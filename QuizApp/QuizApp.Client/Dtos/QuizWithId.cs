namespace QuizApp.Client.Dtos;

public class QuizWithIdDto
{
    public int Id { get; set; }
    public string? Name { get; set; }

    public List<QuestionDto> Questions { get; set; } = [];
}