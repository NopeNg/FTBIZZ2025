using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class MobileConfigViewModel
    {
        [JsonPropertyName("CUSTOMER_ID")]
        public string? CUSTOMER_ID { get; set; }
        [JsonPropertyName("CUSTOMER_NAME")]
        public string? CUSTOMER_NAME { get; set; }
        [JsonPropertyName("CUSTOMER_TAX")]
        public string? CUSTOMER_TAX { get; set; }
        [JsonPropertyName("CUSTOMER_URL")]
        public string? CUSTOMER_URL { get; set; }
        [JsonPropertyName("USER_API")]
        public string? USER_API { get; set; }
        [JsonPropertyName("PASS_API")]
        public string? PASS_API { get; set; }
        [JsonPropertyName("LIST_MENU")]
        public string? LIST_MENU { get; set; }
        [JsonPropertyName("TOKEN")]
        public string? TOKEN { get; set; }
        [JsonPropertyName("IMG_LOGO")]
        public string? IMG_LOGO { get; set; }
        [JsonPropertyName("GS_FIREBASE_ANDROID")]
        public string? GS_FIREBASE_ANDROID { get; set; }
        [JsonPropertyName("GS_FIREBASE_IOS")]
        public string? GS_FIREBASE_IOS { get; set; }

    }
}
 