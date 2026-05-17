using QuizApp.Client.Dtos;

namespace QuizApp.Client.Services;

public interface IQuizApiRequester
{
    public Task<(bool success, int id)> PostQuiz(QuizDto quiz);
    public Task<bool> UpdateQuiz(QuizDto quiz, int id);
    public Task<QuizDto?> GetQuiz(int id);
}