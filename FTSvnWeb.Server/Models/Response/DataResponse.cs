using System.Text.Json.Serialization;
//using Telerik.DataSource;

namespace FTSvnWeb.Server.Models.Account
{
    public class DataResponse<T>
    {
        [JsonPropertyName("Data")]
        public IEnumerable<T>? Data { get; set; }
        [JsonPropertyName("Total")]
        public int Total { get; set; }
        //[JsonPropertyName("AggregateResults")]
        //public IEnumerable<AggregateResult>? AggregateResults { get; set; }

        [JsonPropertyName("Errors")]
        public object? Errors { get; set; }
        // Thêm các thuộc tính khác như AggregateResults nếu cần
    }
}
