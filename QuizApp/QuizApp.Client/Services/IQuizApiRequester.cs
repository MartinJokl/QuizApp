using QuizApp.Client.Dtos;

namespace QuizApp.Client.Services;

public interface IQuizApiRequester
{
    public Task<(bool success, int id)> PostQuiz(QuizDto quiz);
}