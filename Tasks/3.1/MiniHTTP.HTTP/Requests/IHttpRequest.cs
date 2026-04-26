using System.Collections.Generic;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Headers;

namespace MiniHTTP.HTTP.Requests
{
    public interface IHttpRequest
    {
        HttpRequestMethod RequestMethod { get; }
        string Url { get; }
        string Path { get; }
        IHttpHeaderCollection Headers { get; }
        IDictionary<string, string> QueryData { get; }
        IDictionary<string, string> FormData { get; }
    }
}
