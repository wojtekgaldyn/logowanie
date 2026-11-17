using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Net.Http.Headers;
namespace Logowanie
{
    public class KlientApi
    {
        private readonly HttpClient client;
        private readonly string token;
        public const string BaseUrl = "https://api.54-36-162-208.sslip.io";
        public const string AuthScheme = "Bearer";

        public KlientApi(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new Exception("Token jest pusty!");
            }
            this.token = token;
            client = new HttpClient();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthScheme, token);
        }
        public async Task<Uzytkownik> PobierzProfil()
        {
            HttpResponseMessage odpowiedzApi = await client.GetAsync($"{BaseUrl}/api/auth/me");
            string wynik = await odpowiedzApi.Content.ReadAsStringAsync();
            if (!odpowiedzApi.IsSuccessStatusCode) {
                throw new Exception("Nie udało się pobrać profilu: " + wynik);
            }
            OdpowiedzNaLogowanie odpowiedz = JsonSerializer.Deserialize<OdpowiedzNaLogowanie>(wynik);
            return odpowiedz.Uzytkownik;
        }

        public async Task<Uzytkownik> EditProfile(string field, string value)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthScheme, token);
            var data = new Dictionary<string, string>
            {
                { field, value}
            };
            string jsonData = JsonSerializer.Serialize(data);
            using StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage apiAnswer = await client.PatchAsync($"{BaseUrl}/api/auth/me", content);
            string result = await apiAnswer.Content.ReadAsStringAsync();
            if (!apiAnswer.IsSuccessStatusCode)
            {
                throw new Exception("Nie udało się edytować profilu: " + result);
            }
            OdpowiedzNaLogowanie answer = JsonSerializer.Deserialize<OdpowiedzNaLogowanie>(result);
            return answer.Uzytkownik;
        }
    }
}
