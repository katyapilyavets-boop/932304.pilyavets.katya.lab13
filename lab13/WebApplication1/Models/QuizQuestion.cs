namespace WebApplication1.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }
        public int FirstNumber { get; set; }
        public int SecondNumber { get; set; }
        public string Operation { get; set; } = "";
        public int CorrectAnswer { get; set; }
        public int? UserAnswer { get; set; }
        public bool IsCorrect => UserAnswer == CorrectAnswer;

        public string QuestionText => $"{FirstNumber} {Operation} {SecondNumber} = ";
    }
}