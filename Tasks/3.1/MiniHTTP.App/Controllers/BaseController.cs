using System.IO;
using MiniHTTP.HTTP.Responses;
using MiniHTTP.WebServer.Results;

namespace MiniHTTP.App.Controllers
{
    public abstract class BaseController
    {
        protected IHttpResponse View(string viewPath)
        {
            var fullPath = Path.Combine("Views", viewPath.Replace('/', Path.DirectorySeparatorChar));
            var html = File.ReadAllText(fullPath);
            return new HtmlResult(html);
        }

        protected IHttpResponse View(string viewPath, string placeholder, string content)
        {
            var fullPath = Path.Combine("Views", viewPath.Replace('/', Path.DirectorySeparatorChar));
            var html = File.ReadAllText(fullPath);
            html = html.Replace(placeholder, content);
            return new HtmlResult(html);
        }
    }
}
