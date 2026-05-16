using System.ComponentModel.DataAnnotations;

namespace QuizApp.Models;

public class Quiz
{
    public int Id { get; set; }

    // user ID from AspNetUser table.
    [Required]
    public string? OwnerID { get; set; }

    [Required]
    [StringLength(30)]
    public string? Name { get; set; }

    [Required]
    [Length(1, 100)]
    public Question[]? Questions { get; set; }
}

public class Question
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string? Prompt { get; set; }

    [Required]
    [Length(2, 4)]
    public string[]? Answers { get; set; }

    [Required]
    [Range(0, 3)]
    public int CorrectIndex { get; set; }

    [Required]
    [Range(3, 300)]
    public int TimeSeconds { get; set; }
}