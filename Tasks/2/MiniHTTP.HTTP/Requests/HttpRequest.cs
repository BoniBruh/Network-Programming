using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using MiniHTTP.HTTP.Common;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Exceptions;
using MiniHTTP.HTTP.Headers;

namespace MiniHTTP.HTTP.Requests
{
    public class HttpRequest : IHttpRequest
    {
        public HttpRequest(string requestString)
        {
            Headers = new HttpHeaderCollection();
            QueryData = new Dictionary<string, string>();
            FormData = new Dictionary<string, string>();
            ParseRequest(requestString);
        }

        public HttpRequestMethod RequestMethod { get; private set; }
        public string Url { get; private set; }
        public string Path { get; private set; }
        public IHttpHeaderCollection Headers { get; }
        public IDictionary<string, string> QueryData { get; }
        public IDictionary<string, string> FormData { get; }

        private void ParseRequest(string requestString)
        {
            if (string.IsNullOrWhiteSpace(requestString))
                throw new BadRequestException("Empty request.");

            var lines = requestString.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            var requestLine = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (!IsValidRequestLine(requestLine)) throw new BadRequestException("Invalid request line.");

            ParseRequestMethod(requestLine[0]);
            ParseRequestUrl(requestLine[1]);
            ParseRequestPath();

            // headers (between line 1 and empty line)
            var emptyLineIndex = Array.IndexOf(lines, "");
            if (emptyLineIndex < 0) emptyLineIndex = lines.Length;

            ParseHeaders(lines.Skip(1).Take(emptyLineIndex - 1));

            // body (after empty line)
            var body = emptyLineIndex + 1 < lines.Length
                ? string.Join("\n", lines.Skip(emptyLineIndex + 1))
                : string.Empty;

            ParseRequestParameters();
            ParseFormDataParameters(body);
        }

        private static bool IsValidRequestLine(string[] parts) =>
            parts.Length == 3 && parts[2] == GlobalConstants.HttpProtocol;

        private void ParseRequestMethod(string method) =>
            RequestMethod = Enum.Parse<HttpRequestMethod>(method, true);

        private void ParseRequestUrl(string url) => Url = url;

        private void ParseRequestPath()
        {
            var clean = Url.Split('?', '#')[0];
            Path = clean;
        }

        private void ParseHeaders(IEnumerable<string> headerLines)
        {
            foreach (var line in headerLines)
            {
                var idx = line.IndexOf(':');
                if (idx <= 0) continue;
                var key = line[..idx].Trim();
                var val = line[(idx + 1)..].Trim();
                Headers.AddHeader(new HttpHeader(key, val));
            }

            if (!Headers.ContainsHeader(GlobalConstants.HostHeader))
                throw new BadRequestException("Host header missing.");
        }

        private void ParseRequestParameters()
        {
            var q = Url.Contains('?') ? Url.Split('?', '#')[1] : null;
            if (string.IsNullOrWhiteSpace(q)) return;

            foreach (var kv in q.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = kv.Split('=', 2);
                var key = WebUtility.UrlDecode(parts[0]);
                var val = parts.Length > 1 ? WebUtility.UrlDecode(parts[1]) : "";
                QueryData[key] = val;
            }
        }

        private void ParseFormDataParameters(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return;

            foreach (var kv in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = kv.Split('=', 2);
                var key = WebUtility.UrlDecode(parts[0]);
                var val = parts.Length > 1 ? WebUtility.UrlDecode(parts[1]) : "";
                FormData[key] = val;
            }
        }
    }
}
