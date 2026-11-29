using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace GiphyAPIService.Models.Giphy
{
    public class GiphyResponse
    {
        [JsonPropertyName("data")]
        public List<GifObject> Data { get; set; } = new();

        [JsonPropertyName("meta")]
        public Meta Meta { get; set; } = new();

        [JsonPropertyName("pagination")]
        public Pagination Pagination { get; set; } = new();
    }

    public class Meta
    {
        [JsonPropertyName("status")]
        public int Status { get; set; } = 200;

        [JsonPropertyName("msg")]
        public string Msg { get; set; } = "OK";

        [JsonPropertyName("response_id")]
        public string ResponseId { get; set; } = string.Empty;
    }

    public class Pagination
    {
        [JsonPropertyName("total_count")]
        public int TotalCount { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("offset")]
        public int Offset { get; set; }
    }

    public class GifObject
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "gif";

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;     
    }
}