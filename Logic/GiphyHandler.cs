using GiphyAPIService.GiphyAPI;
using GiphyAPIService.Models.Giphy;

namespace GiphyAPIService.Logic
{
    public class GiphyHandler : IGiphyHandler
    {
        private static readonly int MaxGifsToReturn = 100;

        private readonly ICachedGiphyApi _cachedGiphyApi;

        public GiphyHandler(ICachedGiphyApi cachedGiphyApi)
        {
            _cachedGiphyApi = cachedGiphyApi;
        }

        public async Task<List<string>> GetTrendingGifs()
        {
            int offset = 0;
            var gifsUrl = new List<string>();

            while (offset < MaxGifsToReturn)
            {
                var query_result = await _cachedGiphyApi.GetTrendingGifs(new TrendingRequest { Offset = offset });
                
                if (query_result.Count == 0) { break; }

                gifsUrl.AddRange(query_result);
               
                offset += query_result.Count ;
            }
            return gifsUrl;
        }

        public async Task<List<string>> SearchGifs(string term)
        {
            int offset = 0;
            var gifsUrl = new List<string>();

            while (offset < MaxGifsToReturn)
            {
                var query_result = await _cachedGiphyApi.SearchAndFetch(new SearchRequest { Offset = offset, Query = term });

                if (query_result.Count == 0) { break; }

                gifsUrl.AddRange(query_result);

                offset += query_result.Count;
            }
            return gifsUrl;
        }
    }
}