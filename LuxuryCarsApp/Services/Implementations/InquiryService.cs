using LuxuryCarsApp.Models;
using LuxuryCarsApp.Services.Interfaces;

namespace LuxuryCarsApp.Services.Implementations
{
    public class InquiryService : IInquiryService
    {
        private readonly IHttpService _httpService;
        public InquiryService(IHttpService httpService) 
        {
            _httpService = httpService;
        }

        public async Task<InquiryResponseViewModel> AddInquiry(InquiryFormViewModel inquiryFormModel)
        {
            var result = new InquiryResponseViewModel();
            var url = "api/Inquiry";
            inquiryFormModel.VehicleId = 2;
            if (inquiryFormModel != null)
            {
                result = await _httpService.Add<InquiryFormViewModel, InquiryResponseViewModel>(inquiryFormModel, url);
                return result;
            }

            throw new NotImplementedException();
        }

        public async Task<List<Inquiry>> GetAllInquiries()
        {
            var result = new List<Inquiry>();
            var url = "api/Inquiry";

            result = await _httpService.Get<List<Inquiry>>(url);
            if (result == null)
            {
                return [];
            }
            return result;
        }
    }
}
