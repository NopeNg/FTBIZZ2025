using Main.Utilities;
using Share.Constants;
using System.Text.Json.Serialization;

namespace Share.Mobile
{
    public class MobileMenuGroupModel
    {
        [Alias(nameof(Aliases.MMG))]
        [JsonPropertyName("GROUP_ID")] 
        public string? GROUP_ID { get; set; }

        [Alias(nameof(Aliases.MMG))]
        [JsonPropertyName("GROUP_TITLE")] 
        public string? GROUP_TITLE { get; set; }
    }
}
