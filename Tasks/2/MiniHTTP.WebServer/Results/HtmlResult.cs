using System.Text;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.WebServer.Results
{
    public class HtmlResult : HttpResponse
    {
        public HtmlResult(string html, HttpResponseStatusCode status = HttpResponseStatusCode.Ok)
            : base(status)
        {
            AddHeader("Content-Type", "text/html; charset=utf-8");
            Content = Encoding.UTF8.GetBytes(html ?? "");
            AddHeader("Content-Length", Content.Length.ToString());
        }
    }
}
