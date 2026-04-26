namespace MiniHTTP.HTTP.Headers
{
    public class HttpHeader
    {
        public HttpHeader(string key, string value)
        {
            Key = key;
            Value = value;
        }
        public string Key { get; }
        public string Value { get; }
        public override string ToString() => $"{Key}: {Value}";
    }
}
