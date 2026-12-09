using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class List_ContractModel
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }
        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("Value")]
        public float Value { get; set; }
        [JsonPropertyName("SignDate")]
        public DateTime SignDate { get; set; }

        [JsonPropertyName("customer_Id")]
        public int customer_Id { get; set; }

        [JsonPropertyName("MaHD")]
        public string MaHD { get; set; } = string.Empty;
        
    }
}
