namespace QuizApp.Client.Dtos;

public class QuestionDto
{
    public int? Id { get; set; }
    public string? Prompt { get; set; }

    public AnswerDto[] Answers { get; set; } = new AnswerDto[4];

    public int TimeSeconds { get; set; } = 30;

    public QuestionDto()
    {   
        for (int i = 0; i < Answers.Length; i++)
            Answers[i] = new AnswerDto();
    }
}

public class AnswerDto
{
    public string? Text { get; set; }
    public bool Correct { get; set; }
}
