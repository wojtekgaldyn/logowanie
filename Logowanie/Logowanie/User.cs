using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Logowanie
{
    public class User
    {
        [JsonPropertyName("id")]
        public string id { get; set; }

        [JsonPropertyName("email")]
        public string email {  get; set; }

        [JsonPropertyName("displayName")]
        public string displayName { get; set; }

        [JsonPropertyName("bio")]
        public string bio {  get; set; }
    }
}
