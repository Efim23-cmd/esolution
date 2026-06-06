using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace validator
{
    public interface IFioService
    {
        Task<string> GetFullNameAsync();
    }

    public class FioService : IFioService
    {
        private const string FullNameUrl = "http://localhost:4444/TransferSimulator/fullName";

        private readonly HttpClient httpClient;

        public FioService(HttpClient httpClient)
        {
            this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<string> GetFullNameAsync()
        {
            var response = await httpClient.GetAsync(FullNameUrl);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Ошибка HTTP: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var fioResponse = JsonConvert.DeserializeObject<FioResponse>(json);

            return fioResponse?.value ?? string.Empty;
        }

        private class FioResponse
        {
            public string value { get; set; }
        }
    }
}
