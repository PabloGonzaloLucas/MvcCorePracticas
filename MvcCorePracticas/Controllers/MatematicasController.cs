using Microsoft.AspNetCore.Mvc;

namespace MvcCorePracticas.Controllers
{
    public class MatematicasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SumarNumerosGet(int? num1, int? num2)
        {
            ViewBag.num1 = num1;
            ViewBag.num2 = num2;
            return View();
        }


        [HttpGet]
        public IActionResult SumarNumerosPost()
        {
            return View();
        }
    
        [HttpPost]
        public IActionResult SumarNumerosPost(int? num1, int? num2)
        {
            if(num1 != null && num2 != null)
            {
                ViewBag.num1 = 0;
                ViewBag.num2 = 0;
            }
            else
            {
                ViewBag.num1 = num1;
                ViewBag.num2 = num2;
            }

            ViewBag.Mensaje = num1 + num2;
            return View();
        }

        [HttpGet]
        public IActionResult Collatz()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Collatz(int num)
        {
            List<int> collatzArray = new List<int>();
            collatzArray.Add(num);
            while(num > 1)
            {
                if(num % 2 == 0)
                {
                    num = num / 2;
                    collatzArray.Add(num);
                }
                else
                {
                    num = (num * 3) + 1;
                    collatzArray.Add(num);
                }

            }
            return View(collatzArray);
        }
    }
}
