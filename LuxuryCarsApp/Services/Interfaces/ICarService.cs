using LuxuryCarsApp.Models;

namespace LuxuryCarsApp.Services.Interfaces
{
    public interface ICarService
    {
        Task<CarViewModel> AddCar(CarFormViewModel carFormModel);
        Task<CarViewModel> AddCarForm(CarFormViewModel reqModel);
        Task<List<CarViewModel>> GetAllCars();
        Task<List<CarViewModel>> GetRecentCars();
        Task<CarViewModel> GetCarById(int id);
        Task<CarViewModel> UpdateCarForm(int id, CarFormViewModel reqModel);
        Task<CarViewModel> DeleteCar(int id);
    }
}
