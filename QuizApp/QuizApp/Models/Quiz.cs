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
    public List<Question>? Questions { get; set; }
}