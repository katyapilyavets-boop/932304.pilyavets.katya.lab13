using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class QuizService : IQuizService
    {
        private readonly Random _random = new Random();

        public List<QuizQuestion> GenerateQuizQuestions(int count)
        {
            var questions = new List<QuizQuestion>();
            var operations = new[] { "+", "-", "*" };

            for (int i = 0; i < count; i++)
            {
                var operation = operations[_random.Next(operations.Length)];
                int first, second, correctAnswer;

                switch (operation)
                {
                    case "+":
                        first = _random.Next(1, 10);
                        second = _random.Next(1, 10);
                        correctAnswer = first + second;
                        break;
                    case "-":
                        first = _random.Next(1, 15);
                        second = _random.Next(1, first);
                        correctAnswer = first - second;
                        break;
                    case "*":
                        first = _random.Next(1, 6);
                        second = _random.Next(1, 6);
                        correctAnswer = first * second;
                        break;
                    default:
                        continue;
                }

                questions.Add(new QuizQuestion
                {
                    Id = i + 1,
                    FirstNumber = first,
                    SecondNumber = second,
                    Operation = operation,
                    CorrectAnswer = correctAnswer
                });
            }

            return questions;
        }

        public bool CheckAnswer(QuizQuestion question, int userAnswer)
        {
            return question.CorrectAnswer == userAnswer;
        }
    }
}