using System;

namespace MiniHTTP.HTTP.Common
{
    public static class CoreValidator
    {
        public static void ThrowIfNull(object obj, string name)
        {
            if (obj == null) throw new ArgumentNullException(name, $"{name} cannot be null.");
        }

        public static void ThrowIfNullOrEmpty(string text, string name)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException($"{name} cannot be null or empty.", name);
        }
    }
}
