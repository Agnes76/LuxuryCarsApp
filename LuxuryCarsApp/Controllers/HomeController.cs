using System.Diagnostics;
using System.Threading.Tasks;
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

        public HomeController(ILogger<HomeController> logger, ICarService carService,
                              IInquiryService inquiryService, IConfiguration configuration)
        {
            _logger = logger;
            _carService = carService;
            _inquiryService = inquiryService;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _carService.GetRecentCars();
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
