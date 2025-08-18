using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using DualNBackTrainer.Models;
using DualNBackTrainer.Configuration;

namespace DualNBackTrainer.Services.Api
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiService(HttpClient httpClient, IOptions<ApiSettings> apiSettings)
        {
            _httpClient = httpClient;
            _baseUrl = apiSettings.Value.BaseUrl;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/statistics");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<ProgressData?> GetProgressAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/progress");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ProgressData>(_jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting progress: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> SaveProgressAsync(ProgressData progress)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/progress", progress, _jsonOptions);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving progress: {ex.Message}");
                return false;
            }
        }

        public async Task<GameSettings?> GetSettingsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/settings");
                if (response.IsSuccessStatusCode)
                {
                    var settingsData = await response.Content.ReadFromJsonAsync<SettingsDto>(_jsonOptions);
                    if (settingsData != null)
                    {
                        return new GameSettings
                        {
                            NBackLevel = settingsData.NBackLevel,
                            SequenceLength = settingsData.SequenceLength,
                            AudioEnabled = settingsData.AudioEnabled,
                            VisualEnabled = settingsData.VisualEnabled
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting settings: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> SaveSettingsAsync(GameSettings settings)
        {
            try
            {
                var settingsDto = new SettingsDto
                {
                    NBackLevel = settings.NBackLevel,
                    SequenceLength = settings.SequenceLength,
                    AudioEnabled = settings.AudioEnabled,
                    VisualEnabled = settings.VisualEnabled
                };

                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/settings", settingsDto, _jsonOptions);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
                return false;
            }
        }

        public async Task<StatisticsData?> GetStatisticsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/statistics");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<StatisticsData>(_jsonOptions);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting statistics: {ex.Message}");
            }
            return null;
        }

        private class SettingsDto
        {
            public int NBackLevel { get; set; }
            public int SequenceLength { get; set; }
            public bool AudioEnabled { get; set; }
            public bool VisualEnabled { get; set; }
        }
    }
}