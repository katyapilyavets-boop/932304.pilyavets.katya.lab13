using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.Extensions;

namespace WebApplication1.Controllers
{
    public class MockupsController : Controller
    {
        private readonly IQuizService _quizService;

        public MockupsController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Quiz()
        {
            var questions = _quizService.GenerateQuizQuestions(4);
            HttpContext.Session.SetObject("QuizQuestions", questions);
            HttpContext.Session.SetInt32("CurrentQuestion", 0);

            var model = new QuizViewModel
            {
                Questions = questions,
                CurrentQuestionIndex = 0
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Quiz(QuizViewModel model)
        {
            var questions = HttpContext.Session.GetObject<List<QuizQuestion>>("QuizQuestions") ?? new List<QuizQuestion>();
            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;

            if (model.CurrentAnswer.HasValue && currentIndex < questions.Count)
            {
                questions[currentIndex].UserAnswer = model.CurrentAnswer.Value;
                HttpContext.Session.SetObject("QuizQuestions", questions);
            }

            currentIndex++;
            HttpContext.Session.SetInt32("CurrentQuestion", currentIndex);

            if (currentIndex >= questions.Count)
            {
                return RedirectToAction("QuizResult");
            }

            var nextModel = new QuizViewModel
            {
                Questions = questions,
                CurrentQuestionIndex = currentIndex
            };

            return View(nextModel);
        }

        public IActionResult QuizResult()
        {
            var questions = HttpContext.Session.GetObject<List<QuizQuestion>>("QuizQuestions") ?? new List<QuizQuestion>();
            var correctAnswers = questions.Count(q => q.IsCorrect);

            ViewBag.CorrectAnswers = correctAnswers;
            ViewBag.TotalQuestions = questions.Count;

            return View(questions);
        }
    }
}