using System.Threading.Tasks;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.WebServer;
using MiniHTTP.WebServer.Routing;

namespace MiniHTTP.Demo
{
    internal class Launcher
    {
        static async Task Main(string[] args)
        {
            var routes = new ServerRoutingTable();
            var controller = new HomeController();

            routes.Map(HttpRequestMethod.Get, "/", controller.Index);
            routes.Map(HttpRequestMethod.Get, "/about", controller.About);

            var server = new Server(8000, routes);
            await server.StartAsync();
        }
    }
}
