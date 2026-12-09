using Share.Constants;
using Share.Utilities;
using System.Text.Json.Serialization;

namespace Share.Mobile
{
    public class MobileMenuModel
    {
        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_ID")]
        public string MENU_ID { get; set; } = string.Empty;
        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_CODE")]
        public string MENU_CODE { get; set; } = string.Empty;
        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_TITLE")]
        public string MENU_TITLE { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_ICON")] 
        public string MENU_ICON { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_COLOR")] 
        public string MENU_COLOR { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("DEEP_LINK")]
        public string DEEP_LINK { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("GROUP_ID")] 
        public string GROUP_ID { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("PROJECT_ID")] 
        public string PROJECT_ID { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MODULE_ID")] 
        public string MODULE_ID { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_TYPE")] 
        public string MENU_TYPE { get; set; } = string.Empty;

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("MENU_ORDER")] 
        public int MENU_ORDER { get; set; }

        //[Alias(nameof(Aliases.MM))]
        [JsonPropertyName("ACTIVE")]
        public bool ACTIVE { get; set; } = true;

    }
    public class MobileMenuModelWithGroup : MobileMenuModel
    {
        [JsonPropertyName("GROUP_TITLE")]
        public string? GROUP_TITLE { get; set; }

        [JsonPropertyName("PERMISSION_TYPE")]
        public string? PERMISSION_TYPE { get; set; }

    }
    /// <summary>
    /// Model đầu ra dạng Section trả về cho Mobile
    /// </summary>
    public class MobileMenuGroupSection
    {
        [JsonPropertyName("GROUP_ID")]
        public string? GROUP_ID { get; set; }

        [JsonPropertyName("GROUP_TITLE")]
        public string? GROUP_TITLE { get; set; }

        [JsonPropertyName("MENUS")]
        public List<MobileMenuModel> MENUS { get; set; } = new();
    }
}
