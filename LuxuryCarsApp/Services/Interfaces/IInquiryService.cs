using LuxuryCarsApp.Models;

namespace LuxuryCarsApp.Services.Interfaces
{
    public interface IInquiryService
    {
        Task<InquiryResponseViewModel> AddInquiry(InquiryFormViewModel inquiryFormModel);
        Task<List<Inquiry>> GetAllInquiries();
        //Task<LoginResponse> GetCarById(AdminLoginViewModel loginModel);
        //Task<LoginResponse> UpdateCar(AdminLoginViewModel loginModel);
        //Task<LoginResponse> DeleteCar(AdminLoginViewModel loginModel);
    }
}
