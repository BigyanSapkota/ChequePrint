using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CheckPrintMaui.Service
{
     public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string BaseUrl = "https://localhost:7104/"; 
        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(300);
        }



        public async Task<TResponse> PostAsync<TSend, TResponse>(string endpoint, TSend data)
        {
            var url = BaseUrl + endpoint;
            var jsonData = JsonSerializer.Serialize(data);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<TResponse>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
            }

            return JsonSerializer.Deserialize<TResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
         
        }



        public async Task<TResponse> GetAsync<TResponse>(string endpoint)
        {
            var url = BaseUrl + endpoint;
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }


        public async Task<TResponse> PutAsync<TSend,TResponse>(string endpoint, TSend data)
        {
            var url = BaseUrl + endpoint;
            var jsonData = JsonSerializer.Serialize(data);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TResponse>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })!;
        }




        public async Task<bool> UploadFileAsync(string endpoint,FileResult file)
        {
            var url = BaseUrl + endpoint;
            using var stream = await file.OpenReadAsync();
            using var content = new MultipartFormDataContent();

            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue("application/octet-stream");

            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient
                .PostAsync(url, content);

            return response.IsSuccessStatusCode;
        }



    }
}
