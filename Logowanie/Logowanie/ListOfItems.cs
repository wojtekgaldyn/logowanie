using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Logowanie
{
    internal class ListOfItems
    {
        [JsonPropertyName("items")]
        public List<Item> Items { get; set; }

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }
    }
}
