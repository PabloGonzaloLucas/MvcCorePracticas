using Microsoft.AspNetCore.Mvc;
using MvcCorePracticas.Models;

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

        [HttpGet]
        public IActionResult TablaMultiplicar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TablaMultiplicar(int num)
        {
            //List<string> operaciones = new List<string>();
            //List<int> resultados = new List<int>();
            //for(int i = 1; i<= 10; i++)
            //{
            //    operaciones.Add(num + "* " + i);
            //    resultados.Add(num * i);
            //}
            //ViewBag.operaciones = operaciones;
            //ViewBag.resultados = resultados;

            //return View();
            //TablaMultiplicar tabla = new TablaMultiplicar();
            //tabla.Operaciones = new List<string>();
            //tabla.Resultados = new List<int>();
            //for(int i = 1; i<= 10; i++)
            //{
            //    tabla.Operaciones.Add(num + "* " + i);
            //    tabla.Resultados.Add(num * i);
            //}
            //ViewBag.operaciones = tabla.Operaciones;
            //ViewBag.resultados = tabla.Resultados;
            
            //return View(tabla);
            
            List<ResultadoTabla> filas = new List<ResultadoTabla>();
            for(int i = 1; i<= 10; i++)
            {
                ResultadoTabla res = new ResultadoTabla();
                res.operacion = (num + "* " + i);
                res.resultado = num * i;
                filas.Add(res);
            }
           
            
            return View(filas);



        }
    }
}
