using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using MiniHTTP.HTTP.Common;

namespace MiniHTTP.WebServer
{
    public class Server
    {
        private readonly IPEndPoint endPoint;
        private readonly Routing.IServerRoutingTable routingTable;

        public Server(int port, Routing.IServerRoutingTable routingTable)
        {
            this.routingTable = routingTable;
            endPoint = new IPEndPoint(IPAddress.Loopback, port);
        }

        public async Task StartAsync()
        {
            var listener = new TcpListener(endPoint);
            listener.Start();
            System.Console.WriteLine($"Server started on http://{endPoint.Address}:{endPoint.Port}");

            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                _ = new ConnectionHandler(client, routingTable).ProcessRequestAsync();
            }
        }
    }
}

