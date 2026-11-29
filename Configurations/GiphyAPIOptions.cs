namespace GiphyAPIService.Configurations
{
    public class GiphyAPIOptions
    {
        public string ApiKey { get; set; } // The ApiKey should be fetched from a key vault !

        public string BaseUrl { get; set; }

        public int TimeoutSeconds { get; set; }
    }
}