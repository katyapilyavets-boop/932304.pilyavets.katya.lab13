namespace WebApplication1.Models
{
    public class QuizViewModel
    {
        public List<QuizQuestion> Questions { get; set; } = new();
        public int CurrentQuestionIndex { get; set; }
        public int? CurrentAnswer { get; set; }
    }
}