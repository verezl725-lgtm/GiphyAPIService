using GiphyAPIService.Models.Giphy;

namespace GiphyAPIService.Logic
{
    public interface ICachedGiphyApi
    {
        Task<IReadOnlyList<string>> GetTrendingGifs(TrendingRequest request, CancellationToken ct = default);

        Task<IReadOnlyList<string>> SearchAndFetch(SearchRequest request, CancellationToken ct = default);
    }
}