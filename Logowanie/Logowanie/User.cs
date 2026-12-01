using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Logowanie
{
    public class User
    {
        [JsonPropertyName("id")]
        public string id { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string email {  get; set; } = string.Empty;

        [JsonPropertyName("displayName")] 
        public string displayName { get; set; } = string.Empty;

        [JsonPropertyName("bio")]
        public string? bio {  get; set; }
    }
}
