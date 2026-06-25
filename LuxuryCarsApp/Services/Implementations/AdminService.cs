using LuxuryCarsApp.Models;
using LuxuryCarsApp.Services.Interfaces;

namespace LuxuryCarsApp.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IHttpService _httpService;
        public AdminService(IHttpService httpService)
        {
            _httpService = httpService;
        }
        public async Task<LoginResponse> Login(AdminLoginViewModel loginModel)
        {
            var loginResult = new LoginResponse();
            var url = "/login";
            if (loginModel != null)
            {
                loginResult = await _httpService.Add<AdminLoginViewModel, LoginResponse>(loginModel, url);
            }
            return loginResult;
        }
    }
}
