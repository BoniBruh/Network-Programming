using System.Text;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Responses;

namespace MiniHTTP.WebServer.Results
{
    public class TextResult : HttpResponse
    {
        public TextResult(string text, HttpResponseStatusCode status = HttpResponseStatusCode.Ok)
            : base(status)
        {
            AddHeader("Content-Type", "text/plain; charset=utf-8");
            Content = Encoding.UTF8.GetBytes(text ?? "");
            AddHeader("Content-Length", Content.Length.ToString());
        }
    }
}
