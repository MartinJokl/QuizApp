using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models;

public class Question
{
    public int Id { get; set; }

    public int QuizId { get; set; }

    [Required]
    [StringLength(30)]
    public string? Prompt { get; set; }

    [Required]
    [Length(2, 4)]
    public List<Answer>? Answers { get; set; }

    [Required]
    [Range(3, 300)]
    public int TimeSeconds { get; set; }
}

public class Answer
{
    public int Id { get; set; }
    public string? Text { get; set; }
    public int QuestionId { get; set; }

    [Required]
    public bool Correct { get; set; }
}
