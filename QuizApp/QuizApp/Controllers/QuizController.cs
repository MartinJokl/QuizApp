using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizApp.Models;
using QuizApp.Client.Dtos;
using Microsoft.AspNetCore.Authorization;
using QuizApp.Services;
using QuizApp.Dtos;

namespace QuizApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QuizController(QuizDbService quizDbService) : ControllerBase
{
    private readonly QuizDbService _quizDbService = quizDbService;

    // PUT: api/Quiz/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutQuiz(int id, QuizDto quiz)
    {
        await _quizDbService.UpdateQuiz(User, quiz, id);

        return NoContent();
    }

    // POST: api/Quiz
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Quiz>> PostQuiz(QuizDto newQuiz)
    {
        Quiz? quiz = await _quizDbService.CreateQuiz(User, newQuiz);
        if (quiz is null)
            return BadRequest();

        return CreatedAtAction(nameof(GetQuiz), new { id = quiz.Id }, quiz);
    }
    
    // GET: api/Quiz
    [HttpGet]
    public async Task<ActionResult<QuizWithCreatorDto[]>> GetQuizzes()
    {
        QuizWithCreatorDto[] quiz = await _quizDbService.GetQuizzes();
        return Ok(quiz);
    }

    // GET: api/Quiz/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Quiz>> GetQuiz(int id)
    {
        QuizWithEverythingDto? quiz = await _quizDbService.GetQuiz(id);

        if (quiz is null)
        {
            return NotFound();
        }

        return Ok(quiz);
    }
    
    
    // DELETE: api/Quiz/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteQuiz(int id)
    {
        await _quizDbService.DeleteQuiz(User, id);

        return NoContent();
    }
    
}
