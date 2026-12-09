using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Dtos
{
    public class PageView<T>
    {
        [JsonPropertyName("Items")]
        public List<T>? Items { get; set; }
        [JsonPropertyName("Total")]
        public int Total { get; set; }

        [JsonPropertyName("SelectedItems")]
        public List<T>? SelectedItems { get; set; }

        //[JsonPropertyName("AggregateResults")]
        //public Dictionary<string, object> AggregateResults { get; set; } = new Dictionary<string, object>();

        [JsonPropertyName("Errors")]
        public Dictionary<string, List<string>> Errors { get; set; } = new Dictionary<string, List<string>>();
    }
}
