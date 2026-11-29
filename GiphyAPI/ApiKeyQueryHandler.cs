using GiphyAPIService.Configurations;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.Extensions.Options;

namespace GiphyAPIService.GiphyAPI
{
    public class ApiKeyQueryHandler : DelegatingHandler
    {
        private const string ParamName = "api_key";  // The api key value should be fetched from a key vault!
        
        private readonly IOptionsMonitor<GiphyAPIOptions> _options;

        public ApiKeyQueryHandler(IOptionsMonitor<GiphyAPIOptions> options) => _options = options;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken ct)
        {
            var uri = request.RequestUri!;

            if (!HasParam(uri, ParamName))
            {
                var key = Uri.EscapeDataString(_options.CurrentValue.ApiKey);
                var separator = string.IsNullOrEmpty(uri.Query) ? "?" : "&";
                request.RequestUri = new Uri($"{uri.AbsoluteUri}{separator}{ParamName}={key}");
            }

            return base.SendAsync(request, ct);
        }

        private static bool HasParam(Uri uri, string name) =>
            uri.Query.TrimStart('?')
               .Split('&', StringSplitOptions.RemoveEmptyEntries)
               .Any(p => p.StartsWith(name + "=", StringComparison.OrdinalIgnoreCase));
    }
}