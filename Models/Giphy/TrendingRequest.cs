namespace GiphyAPIService.Models.Giphy
{
    public class TrendingRequest
    {
        public int Limit { get; set; } = 25;

        public int Offset { get; set; }

        public string Rating { get; set; } = "g";

        public string Bundle { get; set; } = "messaging_non_clips" ;
    }
}