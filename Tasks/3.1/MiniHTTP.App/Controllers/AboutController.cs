using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.App.Controllers
{
    public class AboutController : BaseController
    {
        public IHttpResponse Index(IHttpRequest request)
        {
            return View("About/Index.html");
        }
    }
}
