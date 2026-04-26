using MiniHTTP.HTTP.Requests;
using MiniHTTP.HTTP.Responses;
using MiniHTTP.WebServer.Results;

namespace MiniHTTP.Demo
{
    public class HomeController
    {
        public IHttpResponse Index(IHttpRequest req)
        {
            var name = req.QueryData.ContainsKey("name") ? req.QueryData["name"] : "World";
            var html = $@"
<!doctype html>
<html>
<head><meta charset=""utf-8""><title>MiniHTTP</title></head>
<body style=""font-family:Segoe UI,Arial,Helvetica,sans-serif"">
  <h1>Hello, {System.Net.WebUtility.HtmlEncode(name)}!</h1>
  <p>Your mini HTTP server is running 🎉</p>
  <p>Try: <a href=""/"">/</a> or <a href=""/about"">/about</a> or <a href=""/?name=You"">/?name=You</a></p>
</body>
</html>";
            return new HtmlResult(html);
        }

        public IHttpResponse About(IHttpRequest req)
            => new TextResult("MiniHTTP.Demo — a tiny educational web server.");
    }
}
