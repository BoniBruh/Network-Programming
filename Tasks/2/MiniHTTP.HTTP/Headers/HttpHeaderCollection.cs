using System.Collections.Generic;
using System.Text;

namespace MiniHTTP.HTTP.Headers
{
    public class HttpHeaderCollection : IHttpHeaderCollection
    {
        private readonly Dictionary<string, HttpHeader> headers = new();

        public void AddHeader(HttpHeader header) => headers[header.Key] = header;

        public bool ContainsHeader(string key) => headers.ContainsKey(key);

        public HttpHeader GetHeader(string key) => headers.TryGetValue(key, out var h) ? h : null;

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var h in headers.Values) sb.AppendLine(h.ToString());
            return sb.ToString().TrimEnd();
        }
    }
}
