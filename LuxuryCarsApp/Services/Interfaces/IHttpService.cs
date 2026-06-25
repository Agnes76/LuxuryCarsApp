namespace LuxuryCarsApp.Services.Interfaces
{
    public interface IHttpService
    {
        Task<TRes> Get<TRes>(string url) where TRes : class;
        Task<TRes> Add<TReq, TRes>(TReq reqModel, string url) where TReq : class
                                               where TRes : class;

        void Put();
        void Delete();
        HttpClient CreateClient();
    }
}
