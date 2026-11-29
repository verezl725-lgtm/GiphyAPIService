namespace GiphyAPIService.Logic
{
    public interface IGiphyHandler
    {
        Task<List<string>> GetTrendingGifs();

        Task<List<string>> SearchGifs(string term);
    }
}