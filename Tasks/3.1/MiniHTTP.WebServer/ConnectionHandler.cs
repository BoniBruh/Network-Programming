using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using MiniHTTP.HTTP.Common;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Exceptions;
using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;
using MiniHTTP.WebServer.Results;

namespace MiniHTTP.WebServer
{
    public class ConnectionHandler
    {
        private readonly TcpClient client;
        private readonly Routing.IServerRoutingTable routing;

        public ConnectionHandler(TcpClient client, Routing.IServerRoutingTable routing)
        {
            this.client = client;
            this.routing = routing;
        }

        public async Task ProcessRequestAsync()
        {
            using var network = client.GetStream();
            try
            {
                var requestText = await ReadRequest(network);
                var request = new HttpRequest(requestText);

                IHttpResponse response = HandleRequest(request);
                var bytes = response.GetBytes();
                await network.WriteAsync(bytes, 0, bytes.Length);
            }
            catch (BadRequestException ex)
            {
                await WriteSimple(network, new TextResult($"400 Bad Request\n{ex.Message}", HttpResponseStatusCode.BadRequest));
            }
            catch (Exception ex)
            {
                await WriteSimple(network, new TextResult($"500 Internal Server Error\n{ex.Message}", HttpResponseStatusCode.InternalServerError));
            }
            finally
            {
                client.Close();
            }
        }

        private async Task<string> ReadRequest(NetworkStream network)
        {
            var buffer = new byte[GlobalConstants.BufferSize];
            var sb = new StringBuilder();
            int bytesRead;

            // read until no more data is immediately available
            do
            {
                bytesRead = await network.ReadAsync(buffer, 0, buffer.Length);
                sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
            }
            while (bytesRead == buffer.Length || network.DataAvailable);

            return sb.ToString();
        }

        private IHttpResponse HandleRequest(IHttpRequest request)
        {
            if (!routing.Contains(request.RequestMethod, request.Path))
                return new TextResult("Not Found", HttpResponseStatusCode.NotFound);

            var handler = routing.Get(request.RequestMethod, request.Path);
            return handler(request);
        }

        private static async Task WriteSimple(NetworkStream network, IHttpResponse response)
        {
            var bytes = response.GetBytes();
            await network.WriteAsync(bytes, 0, bytes.Length);
        }
    }
}
