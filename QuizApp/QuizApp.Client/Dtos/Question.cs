namespace QuizApp.Client.Dtos;

public class QuestionDto
{
    public string? Prompt { get; set; }

    public AnswerDto[] Answers { get; set; } = new AnswerDto[4];

    public int CorrectIndex { get; set; }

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
