using GiphyAPIService.GiphyAPI;
using GiphyAPIService.Models.Giphy;
using System.Collections.Concurrent;

namespace GiphyAPIService.Logic
{
    public class CachedGiphyApi : ICachedGiphyApi
    {
        // For simplicity I cache the queries result from Gifphy api into concurrent dictionaries and also using Lazy to insure only one call to Giphy per specific request 
        // I assume only POD is wroking, if it goes down the cache is erased. 
        // In reality I would be using a either a database or distributed memory like redis key value storage. 
        // Both solutions (database and redis) will support multiple pods , database is more persistent , redis is faster for retrieval.

        // More work can be done to handle error cases or to insure time is not exceeding a certain thrshold  (using cancelation token). 

        private readonly IGiphyApiClient _apiClient;

        private static readonly ConcurrentDictionary<string, Lazy<Task<IReadOnlyList<string>>>> _cache = new();

        public CachedGiphyApi(IGiphyApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<IReadOnlyList<string>> GetTrendingGifs(TrendingRequest request, CancellationToken ct = default)
        {
            string currentDate = DateTime.UtcNow.Date.ToString();
            string key = $"trendingGifs_{currentDate}_{request.Offset}_{request.Limit}_{request.Rating}_{request.Bundle}";
            return _cache.GetOrAdd(key, k => new Lazy<Task<IReadOnlyList<string>>>(() => _apiClient.GetTrendingGifsUrls(request,ct))).Value;
        }

        public Task<IReadOnlyList<string>> SearchAndFetch(SearchRequest request, CancellationToken ct = default)
        {
            string key = $"search_{request.Offset}_{request.Limit}_{request.Rating}_{request.Bundle}_{request.Language}_{request.Query}";
            return _cache.GetOrAdd(key, k => new Lazy<Task<IReadOnlyList<string>>>(() => _apiClient.SearchAndFetchUrls(request,ct))).Value;
        }     
    }
}