namespace NonnaSusy.Services.HttpServices
{
    public interface IHttpServicio
    {
        Task<HttpRespuesta<T>> Get<T>(string url);
        Task<HttpRespuesta<T>> GetPedidos<T>(DateOnly fecha);
        Task<HttpRespuesta<T>> GetTotalProductosPedidos<T>(DateOnly fecha);
        Task<HttpRespuesta<object>> Post<T>(string url, T entidad);
    }
}