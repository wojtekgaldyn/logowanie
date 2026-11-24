using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Logowanie
{
    internal class Item
    {
        [JsonPropertyName("id")]
        public string id { get; set; }

        [JsonPropertyName("name")]
        public string name { get; set; }

        [JsonPropertyName("description")]
        public string description { get; set; }

        [JsonPropertyName("price")]
        public decimal price { get; set; }

        [JsonPropertyName("addedAt")]
        public string addedAt { get; set; }

        [JsonPropertyName("quantity")]
        public int quantity { get; set; }
    }
}
