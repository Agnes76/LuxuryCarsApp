using LuxuryCarsApp.Models;

namespace LuxuryCarsApp.Services.Interfaces
{
    public interface IAdminService
    {
        Task<LoginResponse> Login(AdminLoginViewModel loginModel);
    }
}
