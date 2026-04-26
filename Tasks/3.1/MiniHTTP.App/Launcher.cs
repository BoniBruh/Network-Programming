using System.Threading.Tasks;
using MiniHTTP.App.Controllers;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.WebServer;
using MiniHTTP.WebServer.Routing;

namespace MiniHTTP.App
{
    internal class Launcher
    {
        static async Task Main(string[] args)
        {
            var routingTable = new ServerRoutingTable();

            var homeController = new HomeController();
            var aboutController = new AboutController();

            // Home
            routingTable.Map(HttpRequestMethod.Get, "/", homeController.Index);
            routingTable.Map(HttpRequestMethod.Get, "/home/index", homeController.Index);

            routingTable.Map(HttpRequestMethod.Post, "/home/create", homeController.Create);

            routingTable.Map(HttpRequestMethod.Get, "/home/update", homeController.Update);
            routingTable.Map(HttpRequestMethod.Post, "/home/update", homeController.Update);

            routingTable.Map(HttpRequestMethod.Get, "/home/delete", homeController.Delete);

            // About
            routingTable.Map(HttpRequestMethod.Get, "/about", aboutController.Index);
            routingTable.Map(HttpRequestMethod.Get, "/about/index", aboutController.Index);

            var server = new Server(8000, routingTable);
            await server.StartAsync();
        }
    }
}
