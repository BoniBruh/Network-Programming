using System;
using System.Collections.Generic;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.WebServer.Routing
{
    public class ServerRoutingTable : IServerRoutingTable
    {
        private readonly Dictionary<HttpRequestMethod, Dictionary<string, Func<IHttpRequest, IHttpResponse>>> routes
            = new();

        public void Map(HttpRequestMethod method, string path, Func<IHttpRequest, IHttpResponse> handler)
        {
            if (!routes.ContainsKey(method)) routes[method] = new();
            routes[method][path] = handler;
        }

        public bool Contains(HttpRequestMethod method, string path) =>
            routes.ContainsKey(method) && routes[method].ContainsKey(path);

        public Func<IHttpRequest, IHttpResponse> Get(HttpRequestMethod method, string path) =>
            routes[method][path];
    }
}
