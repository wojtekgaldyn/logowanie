using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Logowanie
{
    internal class ListOfItems
    {
        [JsonPropertyName("items")]
        public List<Item> items { get; set; }

        [JsonPropertyName("page")]
        public int page { get; set; }

        [JsonPropertyName("limit")]
        public int limit { get; set; }

        [JsonPropertyName("total")]
        public int total { get; set; }
    }
}
