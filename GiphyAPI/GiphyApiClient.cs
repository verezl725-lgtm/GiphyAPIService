using GiphyAPIService.Models.Giphy;
using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;

namespace GiphyAPIService.GiphyAPI
{
    public class GiphyApiClient : IGiphyApiClient
    {
        private readonly HttpClient _http;

        public GiphyApiClient(HttpClient http) => _http = http;

        public async Task<GiphyResponse> GetTrendingGifs(TrendingRequest request, CancellationToken ct = default)
        {
            string paramters = $"limit={request.Limit}&offset={request.Offset}&rating={request.Rating}&bundle={request.Bundle}";
            using var response = await _http.GetAsync($"v1/gifs/trending?{paramters}", ct);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new Exception("Not found");
            }
            response.EnsureSuccessStatusCode();
            GiphyResponse? giphyResponse = await response.Content.ReadFromJsonAsync<GiphyResponse>(ct);
            if (giphyResponse != null)
            {
                return giphyResponse;
            }
            else
            {
                throw new Exception();
            }
        }

        public async Task<IReadOnlyList<string>> GetTrendingGifsUrls(TrendingRequest request, CancellationToken ct = default)
        {
            var result = await GetTrendingGifs(request, ct);
            return result.Data.Select(obj => obj.Url).ToList();
        }

        public async Task<GiphyResponse> SearchAndFetch(SearchRequest request, CancellationToken ct = default)
        {
            string parameters = $"limit={request.Limit}&offset={request.Offset}&rating={request.Rating}&bundle={request.Bundle}&lang={request.Language}&q={Uri.EscapeDataString(request.Query)}";
            using var response = await _http.GetAsync($"v1/gifs/search?{parameters}", ct);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new Exception("Not found");
            }
            response.EnsureSuccessStatusCode();
            GiphyResponse? giphyResponse = await response.Content.ReadFromJsonAsync<GiphyResponse>(ct);
            if (giphyResponse != null)
            {
                return giphyResponse;
            }
            else
            {
                throw new Exception();
            }
        }

        public async Task<IReadOnlyList<string>> SearchAndFetchUrls(SearchRequest request, CancellationToken ct = default)
        {
            var result = await SearchAndFetch(request, ct);
            return result.Data.Select(obj => obj.Url).ToList();
        }
    }
}