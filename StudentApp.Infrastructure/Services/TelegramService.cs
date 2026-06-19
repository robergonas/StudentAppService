using Microsoft.Extensions.Configuration;
using StudentApp.Domain.Interfaces;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace StudentApp.Infrastructure.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public TelegramService(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public async Task SendMessageAsync(long chatId, string message)
        {
            var token = _config["TelegramSettings:BotToken"];
            var url = $"https://api.telegram.org/bot{token}/sendMessage";

            var payload = new { chat_id = chatId, text = message, parse_mode = "Markdown" };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response=await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {                
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error enviando a Telegram: {error}");
            }
        }
    }
}
