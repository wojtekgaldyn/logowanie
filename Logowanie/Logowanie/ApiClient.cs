using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Headers;
using System.Text.Json;
namespace Logowanie
{
    public class ApiClient
    {
        private readonly HttpClient client;
        private readonly string? token;
        public const string BaseUrl = "https://api.54-36-162-208.sslip.io";
        public const string AuthScheme = "Bearer";

        public ApiClient(string? token = null) : this(new HttpClientHandler(), token)
        {   
        }
        public ApiClient(HttpMessageHandler handler, string? token = null)
        {
            this.token = token;
            client = new HttpClient(handler);
            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthScheme, token);
            }
        }
        // Login to profile
        public async Task<LoginResponse> LoginProfile(string email, string password)
        {
            var data = new
            {
                email = email,
                password = password
            };
            string jsonData = JsonSerializer.Serialize(data);
            using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage apiResponse = await client.PostAsync($"{BaseUrl}/api/auth/login", content);
            string result = await apiResponse.Content.ReadAsStringAsync();
            if(!apiResponse.IsSuccessStatusCode)
            {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
            return JsonSerializer.Deserialize<LoginResponse>(result) ?? throw new JsonException("API returned an empty profile response.");
        }
        // Register profile
        public async Task Register(string email, string password, string displayName)
        {
            var data = new
            {
                email = email,
                password = password,
                displayName = displayName
            };
            string jsonData = JsonSerializer.Serialize(data);
            using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            HttpResponseMessage apiResponse = await client.PostAsync($"{BaseUrl}/api/auth/register", content);
            if (!apiResponse.IsSuccessStatusCode)
            {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
        }
        // Download profile data
        public async Task<User> DownloadProfile()
        {
            HttpResponseMessage apiResponse = await client.GetAsync($"{BaseUrl}/api/auth/me");
            string result = await apiResponse.Content.ReadAsStringAsync();
            if (!apiResponse.IsSuccessStatusCode) {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
            LoginResponse response = JsonSerializer.Deserialize<LoginResponse>(result) ?? throw new JsonException("API returned an empty profile response.");
            return response.Uzytkownik;
        }
        // Edit profile data
        public async Task<User> EditProfile(string field, string value)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthScheme, token);
            var data = new Dictionary<string, string>
            {
                { field, value}
            };
            string jsonData = JsonSerializer.Serialize(data);
            using StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage apiResponse = await client.PatchAsync($"{BaseUrl}/api/auth/me", content);
            string result = await apiResponse.Content.ReadAsStringAsync();
            if (!apiResponse.IsSuccessStatusCode)
            {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
            LoginResponse response = JsonSerializer.Deserialize<LoginResponse>(result) ?? throw new JsonException("API returned an empty profile response.");
            return response.Uzytkownik;
        }
        // Delete profile
        public async Task DeleteProfile(string password)
        {
            var data = new
            {
                password = password
            };
            string jsonData = JsonSerializer.Serialize(data);
            using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            using var request = new HttpRequestMessage(HttpMethod.Delete, $"{ApiClient.BaseUrl}/api/auth/me");
            request.Content = content;
            HttpResponseMessage apiResponse = await client.SendAsync(request);
            if (!apiResponse.IsSuccessStatusCode)
            {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
        }
        // Logout profile
        public async Task LogoutProfile()
        {
            HttpResponseMessage apiResponse = await client.PostAsync($"{ApiClient.BaseUrl}/api/auth/logout", null);
            if (!apiResponse.IsSuccessStatusCode)
            {
                string error = await apiResponse.Content.ReadAsStringAsync();
                throw new ApiException(apiResponse.StatusCode, error);
            }
        }
    }
}
