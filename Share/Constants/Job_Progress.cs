using System.Text.Json.Serialization;

namespace Share.Constants
{
    public class Job_Progress
    {
        public static string I = "I";
        public static string II = "II";
        public static string III = "III";
        public static string IV = "IV";

        public static string SEND = "SEND";
        public static string RECEIVED = "RECEIVED";
    }
    public class Dm_Progress
    {
        [JsonPropertyName("ID")]
        public string ID { get; set; } = string.Empty;
        [JsonPropertyName("NAME")]
        public string NAME { get; set; } = string.Empty;
    }

    public class Dm_SendHD
    {
        [JsonPropertyName("ID")]
        public string ID { get; set; } = string.Empty;
        [JsonPropertyName("NAME")]
        public string NAME { get; set; } = string.Empty;
    }

    


}
