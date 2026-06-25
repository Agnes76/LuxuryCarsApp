using LuxuryCarsApp.Models;
using LuxuryCarsApp.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Newtonsoft.Json;
using static System.Net.WebRequestMethods;

namespace LuxuryCarsApp.Services.Implementations
{
    public class CarService : ICarService
    {
        private readonly IHttpService _httpService;
        public CarService(IHttpService httpService) 
        {
            _httpService = httpService;
        }

        public async Task<CarViewModel> AddCar(CarFormViewModel carFormModel)
        {
            var result = new CarViewModel();
            var url = "api/Car";
            if (carFormModel != null)
            {
                result = await _httpService.Add<CarFormViewModel, CarViewModel>(carFormModel, url);
                return result;
            }
            
            throw new NotImplementedException();
        }

        public async Task<CarViewModel> AddCarForm(CarFormViewModel reqModel)
        {
            var htpClient =  _httpService.CreateClient();
            var url = "api/Car";

            // Build multipart form instead of JSON
            var formData = new MultipartFormDataContent();
            // Add regular fields
            formData.Add(new StringContent(reqModel.Make ?? ""), "Make");
            formData.Add(new StringContent(reqModel.CarModel ?? ""), "CarModel");
            formData.Add(new StringContent(reqModel.Year.ToString()), "Year");
            formData.Add(new StringContent(reqModel.Price.ToString()), "Price");
            formData.Add(new StringContent(reqModel.Description ?? ""), "Description");

            // Add file if present
            if (reqModel.Image != null && reqModel.Image.Length > 0)
            {
                var stream = reqModel.Image.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(reqModel.Image.ContentType);
                formData.Add(fileContent, "File", reqModel.Image.FileName);
            }

            var req = new HttpRequestMessage(HttpMethod.Post, "https://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/api/Car")
            {
                Content = formData
            };

            var httpResponse = await htpClient.SendAsync(req);
            var stringRes = await httpResponse.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CarViewModel>(stringRes);
            return result;
        }

        public async Task<CarViewModel> DeleteCar(int id)
        {
            var htpClient = _httpService.CreateClient();
            var url = $"api/Car{id}";

            var req = new HttpRequestMessage(HttpMethod.Delete, $"https://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/api/Carhttps://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/api/Car/{id}");

            var httpResponse = await htpClient.SendAsync(req);
            var stringRes = await httpResponse.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CarViewModel>(stringRes);
            return result;
        }

        public async Task<List<CarViewModel>> GetAllCars()
        {
            var result = new List<CarViewModel>();
            var carResponse = new List<Car>();
            var url = "api/Car";

            carResponse = await _httpService.Get<List<Car>>(url);
            if (result == null)
            {
                return [];
            }
            
            foreach (var item in carResponse)
            {
                var carView = new CarViewModel()
                {
                    Id = item.Id,
                    Make = item.Make,
                    CarModel = item.Model,
                    ImageUrl = item.ImageUrl,
                    Year = item.Year,
                    Price = item.Price,
                    Description = item.Description
                };
                result.Add(carView);
            }
            return result;
        }

        public async Task<CarViewModel> GetCarById(int id)
        {
            var result = new CarViewModel();
            var car = new Car();
            var url = $"api/Car/{id}";

            car = await _httpService.Get<Car>(url);
            if (result == null)
            {
                throw new Exception("Resource not found");
            }
            result.Id = car.Id;
            result.Make = car.Make;
            result.CarModel = car.Model;
            result.ImageUrl = car.ImageUrl;
            result.Year = car.Year;
            result.Price = car.Price;
            result.Description = car.Description;
            return result;
        }

        public async Task<CarViewModel> UpdateCarForm(int id, CarFormViewModel reqModel)
        {
            var htpClient = _httpService.CreateClient();
            var url = $"api/Car/{id}";

            // Build multipart form instead of JSON
            var formData = new MultipartFormDataContent();
            // Add regular fields
            formData.Add(new StringContent(reqModel.Make ?? ""), "Make");
            formData.Add(new StringContent(reqModel.CarModel ?? ""), "CarModel");
            formData.Add(new StringContent(reqModel.Year.ToString()), "Year");
            formData.Add(new StringContent(reqModel.Price.ToString()), "Price");
            formData.Add(new StringContent(reqModel.Description ?? ""), "Description");

            // Add file if present
            if (reqModel.Image != null && reqModel.Image.Length > 0)
            {
                var stream = reqModel.Image.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(reqModel.Image.ContentType);
                formData.Add(fileContent, "File", reqModel.Image.FileName);
            }

            var req = new HttpRequestMessage(HttpMethod.Put, $"https://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/api/Car/{id}")
            {
                Content = formData
            };

            var httpResponse = await htpClient.SendAsync(req);
            var stringRes = await httpResponse.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CarViewModel>(stringRes);
            return result;
        }

        public async Task<List<CarViewModel>> GetRecentCars()
        {
            var result = new List<CarViewModel>(3);
            var carResponse = new List<Car>();
            var url = "api/Car";

            carResponse = await _httpService.Get<List<Car>>(url);

            if (result == null)
            {
                return [];
            }

            foreach (var item in carResponse)
            {
                var carView = new CarViewModel()
                {
                    Id = item.Id,
                    Make = item.Make,
                    CarModel = item.Model,
                    ImageUrl = item.ImageUrl,
                    Year = item.Year,
                    Price = item.Price,
                    Description = item.Description
                };
                result.Add(carView);
            }
            return result;
        }
    }
}
