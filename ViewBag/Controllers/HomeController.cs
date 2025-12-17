using Microsoft.AspNetCore.Mvc;
using ViewBag.Models;

namespace ViewBag.Controllers
{
    public class HomeController:Controller
    {
        public IActionResult Index()
        {
            List<Car> cars = new List<Car>()
        {
            new Car { Id=1,Model="525",Brand = "BMW",ReleaseYear = 2006},
            new Car { Id=2,Model="528i",Brand = "BMW",ReleaseYear = 2014},
            new Car { Id=3,Model="750l",Brand = "BMW",ReleaseYear = 2003}
            
        };
            ViewData["cars"]= cars;
            return View();
        }
        public IActionResult Result()
        {
            bool operationResult = true;

            ViewBag.IsSuccess = operationResult;

            if (ViewBag.IsSuccess)
            {
                ViewBag.Message = "Əməliyyat uğurla yerinə yetirildi";
            }
            else
            {
                ViewBag.Message = "Əməliyyat zamanı xəta baş verdi";
            }


            return View();
        }

    }
}
