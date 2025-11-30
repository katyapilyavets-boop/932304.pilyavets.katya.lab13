using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IQuizService
    {
        List<QuizQuestion> GenerateQuizQuestions(int count);
        bool CheckAnswer(QuizQuestion question, int userAnswer);
    }
}