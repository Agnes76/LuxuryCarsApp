using System.Diagnostics;
using LuxuryCarsApp.Models;
using LuxuryCarsApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarsApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICarService _carService;
        private readonly IInquiryService _inquiryService;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger,ICarService carService, 
                              IInquiryService inquiryService, IConfiguration configuration)
        {
            _logger = logger;
            _carService = carService;
            _inquiryService = inquiryService;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var model = new List<CarViewModel>()
            {
                  new CarViewModel { Make = "Toyota", CarModel = "Corolla", ImageUrl = "https://images.unsplash.com/photo-1775499806568-75cf84926f0a?w=800&h=500&fit=crop&auto=format" },
                  new CarViewModel { Make = "Honda", CarModel = "Civic", ImageUrl = "https://images.unsplash.com/photo-1551432615-469d73f41b97?w=800&h=500&fit=crop&auto=format" },
                  new CarViewModel { Make = "BMW", CarModel = "X5", ImageUrl = "https://images.unsplash.com/photo-1750670950981-f068553dc21e?w=800&h=500&fit=crop&auto=format" }
            };
            return View(model);
        }

        public async Task<IActionResult> GetAllCars()
        {
            ViewData["ApiBaseUrl"] = _configuration["ApiSettings:BaseUrl"];
            var cars = await _carService.GetAllCars();  
            return View(cars);
        }

        public async Task<ActionResult> Details(int id)
        {
            var car = await _carService.GetCarById(id);
            return View(car);
        }

        [HttpGet]
        public ActionResult Contact(int id)
        {
            var model = new InquiryFormViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> Contact(InquiryFormViewModel inquiryForm)
        {
            await _inquiryService.AddInquiry(inquiryForm);
            TempData["SuccessMessage"] = "success";
            return RedirectToAction(nameof(Contact));
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
