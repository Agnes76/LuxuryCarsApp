using LuxuryCarsApp.Models;
using LuxuryCarsApp.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LuxuryCarsApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly ICarService _carService;
        private readonly IInquiryService _inquiryService;

        public AdminController(IAdminService adminService, ICarService carService, IInquiryService inquiryService) 
        {
            _adminService = adminService;
            _carService = carService;
            _inquiryService = inquiryService;
        }
        // GET: AdminController1
        public async Task<ActionResult> Index()
        {
            var inquiryList = await _inquiryService.GetAllInquiries();
            var model = new AdminDashboardViewModel()
            {
                NewInquiriesToday = 1,
                AvailableVehicles = 1,
                ActiveListings = 1,
                RecentInquiries = inquiryList
                
            };
            return View(model);
        }

        // GET: AdminController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AdminController1/Create
        public ActionResult Login()
        {
            var model = new AdminLoginViewModel();
            return View(model);
        }

        // POST: AdminController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(AdminLoginViewModel model)
        {
            try
            {
                await _adminService.Login(model);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult AddCar()
        {
            var model = new CarFormViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCar([FromForm] CarFormViewModel model, IFormFile? file)
        {
            try
            {
                if (file != null && file.Length > 0)
                {
                    model.Image = file;
                }
                await _carService.AddCarForm(model);
                TempData["SuccessMessage"] = "success";
                return RedirectToAction(nameof(AddCar));
                //return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        
        public async Task<ActionResult> Inquiries()
        {
            var model = await _inquiryService.GetAllInquiries();
            return View(model);
        }

        public async Task<ActionResult> EditCar(int id)
        {
            // Check TempData first to show success modal
            if (TempData["SuccessMessage"] != null)
            {
                TempData.Keep("SuccessMessage"); // keep it for the view to read
            }
            var car = await _carService.GetCarById(id);
            if (car == null) return NotFound();

            var form = new CarFormViewModel
            {
                Id = car.Id,
                Make = car.Make,
                CarModel = car.CarModel,
                Year = car.Year,
                Price = car.Price,
                Mileage = car.Mileage,
                FuelType = car.FuelType,
                Transmission = car.Transmission,
                Description = car.Description,
                ImageUrl = car.ImageUrl
            };

            return View(form);
        }

        // POST: AdminController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, [FromForm] CarFormViewModel model, IFormFile? file)
        {
            try
            {
                if (file != null && file.Length > 0)
                {
                    model.Image = file;
                }
                await _carService.UpdateCarForm(id,model);
                TempData["SuccessMessage"] = "success";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AdminController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AdminController1/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCar(int id, IFormCollection collection)
        {
            try
            {
                await _carService.DeleteCar(id);
                return RedirectToAction(nameof(HomeController.GetAllCars), "Home");
            }
            catch
            {
                return View();
            }
        }
    }
}
