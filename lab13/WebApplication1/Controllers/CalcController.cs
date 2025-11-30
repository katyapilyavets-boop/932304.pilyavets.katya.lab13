using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System;

namespace WebApplication1.Controllers
{
    public class CalcController : Controller
    {
        // 1. Manual parsing in single action
        public IActionResult Manual()
        {
            if (HttpContext.Request.Method == "POST")
            {
                try
                {
                    int num1 = Convert.ToInt32(HttpContext.Request.Form["num1"]);
                    int num2 = Convert.ToInt32(HttpContext.Request.Form["num2"]);
                    string operation = HttpContext.Request.Form["operation"].ToString();

                    string result = Calculate(num1, num2, operation);
                    ViewBag.Result = result;
                }
                catch (Exception ex)
                {
                    ViewBag.Result = $"Error: {ex.Message}";
                }
            }
            return View();
        }

        // 2. Manual parsing in separate actions
        [HttpGet]
        public IActionResult ManualWithSeparateHandlers()
        {
            return View();
        }

        [HttpPost]
        [ActionName("ManualWithSeparateHandlers")]
        public IActionResult ManualWithSeparateHandlersPost()
        {
            try
            {
                int num1 = Convert.ToInt32(HttpContext.Request.Form["num1"]);
                int num2 = Convert.ToInt32(HttpContext.Request.Form["num2"]);
                string operation = HttpContext.Request.Form["operation"].ToString();

                string result = Calculate(num1, num2, operation);
                return View("Result", result);
            }
            catch (Exception ex)
            {
                return View("Result", $"Error: {ex.Message}");
            }
        }

        // 3. Model binding (parameters)
        [HttpGet]
        public IActionResult ModelBindingInParameters()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ModelBindingInParameters(int num1, int num2, string operation)
        {
            try
            {
                string result = Calculate(num1, num2, operation ?? "");
                return View("Result", result);
            }
            catch (Exception ex)
            {
                return View("Result", $"Error: {ex.Message}");
            }
        }

        // 4. Model binding (separate model)
        [HttpGet]
        public IActionResult ModelBindingInSeparateModel()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ModelBindingInSeparateModel(CalculationModel model)
        {
            try
            {
                string result = Calculate(model.Num1, model.Num2, model.Operation ?? "");
                return View("Result", result);
            }
            catch (Exception ex)
            {
                return View("Result", $"Error: {ex.Message}");
            }
        }

        private string Calculate(int num1, int num2, string operation)
        {
            return operation switch
            {
                "+" => $"{num1} + {num2} = {num1 + num2}",
                "-" => $"{num1} - {num2} = {num1 - num2}",
                "*" => $"{num1} * {num2} = {num1 * num2}",
                "/" => num2 == 0 ? "Division by zero!" : $"{num1} / {num2} = {num1 / num2}",
                _ => "Unknown operation"
            };
        }
    }
}