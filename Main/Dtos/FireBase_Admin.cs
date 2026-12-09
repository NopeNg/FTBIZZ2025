using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Main.Dtos
{
    public class FireBase_Admin
    {
        [JsonPropertyName("type")]
        public string? type { get; set; }
        [JsonPropertyName("project_id")]
        public string? project_id { get; set; }
        [JsonPropertyName("private_key_id")]
        public string? private_key_id { get; set; }
        [JsonPropertyName("private_key")]
        public string? private_key { get; set; }
        [JsonPropertyName("client_email")]
        public string? client_email { get; set; }
        [JsonPropertyName("client_id")]
        public string? client_id { get; set; }
        [JsonPropertyName("auth_uri")]
        public string? auth_uri { get; set; }
        [JsonPropertyName("token_uri")]
        public string? token_uri { get; set; }
        [JsonPropertyName("auth_provider_x509_cert_url")]
        public string? auth_provider_x509_cert_url { get; set; }
        [JsonPropertyName("client_x509_cert_url")]
        public string? client_x509_cert_url { get; set; }
        [JsonPropertyName("universe_domain")]
        public string? universe_domain { get; set; }
        [JsonPropertyName("project_number")]
        public string? project_number { get; set; }
    }
    public static class FireBaseCache
    {
        /// <summary>
        /// Dùng cho api Hrm, đơn lẻ
        /// </summary>
        public static FireBase_Admin Admin = new();
        /// <summary>
        /// Dùng cho api Customer, Mỗi công ty 1 mã Firebase Appcheck khác nhau
        /// </summary>
        public static readonly ConcurrentDictionary<string, FireBase_Admin> Configs = new(StringComparer.OrdinalIgnoreCase);

        public static FireBase_Admin Get(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
            {
                return new FireBase_Admin();
            }

            // Dùng TryGetValue để lấy trực tiếp từ ConcurrentDictionary cực kỳ nhanh và an toàn
            if (FireBaseCache.Configs.TryGetValue(customerId.Trim(), out var firebaseConfig))
            {
                return firebaseConfig;
            }

            return new FireBase_Admin();
        }
    }
}
