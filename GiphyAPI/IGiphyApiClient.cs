using GiphyAPIService.Models.Giphy;

namespace GiphyAPIService.GiphyAPI
{
    public interface IGiphyApiClient
    {
        Task<GiphyResponse> GetTrendingGifs(TrendingRequest request, CancellationToken ct = default);

        Task<GiphyResponse> SearchAndFetch(SearchRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<string>> GetTrendingGifsUrls(TrendingRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<string>> SearchAndFetchUrls(SearchRequest request, CancellationToken ct = default);
    }
}