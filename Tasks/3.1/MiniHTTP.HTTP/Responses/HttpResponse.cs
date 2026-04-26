using System;
using System.Text;
using MiniHTTP.HTTP.Common;
using MiniHTTP.HTTP.Enums;
using MiniHTTP.HTTP.Headers;

namespace MiniHTTP.HTTP.Responses
{
    public class HttpResponse : IHttpResponse
    {
        public HttpResponse(HttpResponseStatusCode statusCode)
        {
            StatusCode = statusCode;
            Headers = new HttpHeaderCollection();
            Content = Array.Empty<byte>();
        }

        public HttpResponseStatusCode StatusCode { get; set; }
        public IHttpHeaderCollection Headers { get; }
        public byte[] Content { get; set; }

        public void AddHeader(string key, string value) => Headers.AddHeader(new HttpHeader(key, value));

        public override string ToString()
        {
            var statusText = StatusCode.ToString();
            var sb = new StringBuilder();
            sb.Append($"{GlobalConstants.HttpProtocol} {(int)StatusCode} {statusText}{GlobalConstants.NewLine}");
            sb.Append(Headers.ToString());
            sb.Append(GlobalConstants.NewLine);
            sb.Append(GlobalConstants.NewLine);
            return sb.ToString();
        }

        public byte[] GetBytes()
        {
            var head = Encoding.UTF8.GetBytes(ToString());
            var bytes = new byte[head.Length + Content.Length];
            Buffer.BlockCopy(head, 0, bytes, 0, head.Length);
            Buffer.BlockCopy(Content, 0, bytes, head.Length, Content.Length);
            return bytes;
        }
    }
}
