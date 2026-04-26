using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Headers;

namespace MiniHTTP.HTTP.Responses
{
    public interface IHttpResponse
    {
        HttpResponseStatusCode StatusCode { get; set; }
        IHttpHeaderCollection Headers { get; }
        byte[] Content { get; set; }

        void AddHeader(string key, string value);
        string ToString();
        byte[] GetBytes();
    }
}
