using System.Text.Json.Serialization;

namespace FTSvnWeb.Api.Models.Sys
{
    public class dataResponse
    {
        [JsonPropertyName("Data")]
        public object? Data { get; set; }
        [JsonPropertyName("Total")]
        public int Total { get; set; }
        [JsonPropertyName("AggregateResults")]
        public Dictionary<string, object> AggregateResults { get; set; } = new Dictionary<string, object>();

        [JsonPropertyName("Errors")]
        public Dictionary<string, List<string>> Errors { get; set; } = new Dictionary<string, List<string>>();
        // Thêm các thuộc tính khác như AggregateResults nếu cần
    }
}
