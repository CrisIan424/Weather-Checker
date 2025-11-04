using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace WeatherChecker
{
    public static class WeatherChecker
    {
        private static readonly string apiKey = "9d79a88a67e31032ad1eab0fbe465f98";  // <- Replace with your actual key
        private static readonly string baseUrl = "http://api.openweathermap.org/data/2.5/";

        public static async Task<JObject> GetCurrentWeather(string city)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";
                var response = await client.GetStringAsync(url);
                return JObject.Parse(response);
            }
        }

        public static async Task<JObject> Get5DayForecast(string city)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={apiKey}&units=metric";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"Error fetching forecast: {response.StatusCode}");
                }

                string json = await response.Content.ReadAsStringAsync();
                return JObject.Parse(json);
            }
        }
    }
}