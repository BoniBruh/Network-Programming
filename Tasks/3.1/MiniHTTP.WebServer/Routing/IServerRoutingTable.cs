using System;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.WebServer.Routing
{
    public interface IServerRoutingTable
    {
        void Map(HttpRequestMethod method, string path, Func<IHttpRequest, IHttpResponse> handler);
        bool Contains(HttpRequestMethod method, string path);
        Func<IHttpRequest, IHttpResponse> Get(HttpRequestMethod method, string path);
    }
}

