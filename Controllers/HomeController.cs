using Microsoft.AspNetCore.Mvc;
using PILMS.UI.EXP.Models;
using System.Diagnostics;

namespace PILMS.UI.EXP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
       

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


      
        public IActionResult Fashion1()
        {
            
            return View();
        }

        public IActionResult Electronic1()
        {
            return View();
        }


        public IActionResult Electronic2()
        {
            return View();
        }

        public IActionResult Electronic3()
        {
            return View();
        }

        public IActionResult Fashion2()
        {
            return View();
        }

        public IActionResult Fashion3()
        {
            return View();
        }

        public IActionResult Fashion4()
        {
            return View();
        }

        public IActionResult Fashion5()
        {
            return View();
        }

        public IActionResult Fashion6()
        {
            return View();
        }

        public IActionResult Fashion7()
        {
            return View();
        }

        public IActionResult Furniture1()
        {
            return View();
        }
        public IActionResult Furniture2()
        {
            return View();
        }

        public IActionResult Furniture3()
        {
            return View();
        }

        public IActionResult Jewellery1()
        {
            return View();
        }

        public IActionResult Jewellery2()
        {
            return View();
        }

        public IActionResult Jewellery3()
        {
            return View();
        }

        public IActionResult Marketplace1()
        {
            return View();
        }

      

        public IActionResult Marketplace3()
        {
            return View();
        }


        public IActionResult Vegetable1()
        {
            return View();
        }

        public IActionResult Vegetable2()
        {
            return View();
        }

        public IActionResult Vegetable3()
        {
            return View();
        }

        public IActionResult Vegetable4()
        {
            return View();
        }

        public IActionResult Vegetable5()
        {
            return View();
        }

        public IActionResult Videoslider()
        {
            return View();
        }
        
     
        //ABHI
        public IActionResult Gym()
        {

            return View();
        }

        public IActionResult Pets()
        {
            return View();
        }

        public IActionResult Nursery()
        {
            return View();
        }
        public IActionResult Game()
        {
            return View();
        }
        public IActionResult Flower()
        {
            return View();
        }
        public IActionResult Perfume()
        {
            return View();
        }

        public IActionResult Bicycle()
        {
            return View();
        }
        public IActionResult Tools()
        {
            return View();
        }
        public IActionResult Gradient()
        {
            return View();
        }
        public IActionResult Light()
        {
            return View();
        }
        public IActionResult Left_Sidebar()
        {
            return View();
        }


        //HEMANTH
        public IActionResult Christmas()
        {

            return View();
        }

        public IActionResult Beauty()
        {

            return View();
        }

        public IActionResult Kids()
        {

            return View();
        }

        public IActionResult Shoes()
        {

            return View();
        }

        public IActionResult Books()
        {

            return View();
        }

        public IActionResult Goggles()
        {

            return View();
        }

        public IActionResult Marijuana()
        {

            return View();
        }

        public IActionResult Bags()
        {

            return View();
        }


        public IActionResult Watch()
        {

            return View();
        }

        public IActionResult Medical()
        {
            return View();
        }

        public IActionResult Metro()
        {
            return View();
        }

        public IActionResult Marketplace2()
        {
            return View();
        }

        public IActionResult Marketplace4()
        {
            return View();
        }

        public IActionResult NFT()
        {
            return View();
        }


    }
}
