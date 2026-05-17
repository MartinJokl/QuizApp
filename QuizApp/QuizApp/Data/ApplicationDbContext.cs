using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuizApp.Client.Dtos;
using QuizApp.Models;

namespace QuizApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Quiz> Quiz { get; set; } = default!;
    public DbSet<Question> Question { get; set; } = default!;
    public DbSet<Answer> Answer { get; set; } = default!;
}
