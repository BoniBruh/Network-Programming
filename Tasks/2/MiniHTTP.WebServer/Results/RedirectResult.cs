using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.WebServer.Results
{
    public class RedirectResult : HttpResponse
    {
        public RedirectResult(string location)
            : base(HttpResponseStatusCode.SeeOther)
        {
            AddHeader("Location", location);
            AddHeader("Content-Length", "0");
        }
    }
}
