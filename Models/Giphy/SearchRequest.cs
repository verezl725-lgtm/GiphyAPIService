namespace GiphyAPIService.Models.Giphy
{
    public class SearchRequest
    {
        public int Limit { get; set; } = 25;

        public int Offset { get; set; } 

        public string Rating { get; set; } = "g";

        public string Language { get; set; } = "en";
    
        public string Query { get; set; } = string.Empty;

        public string Bundle { get; set; } = "messaging_non_clips";
    }
}