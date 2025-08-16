using Microsoft.JSInterop;
using System.Text.Json;
using DualNBackTrainer.Models;
using DualNBackTrainer.Services.Api;

namespace DualNBackTrainer.Services
{
    public interface IGameStorageService
    {
        Task<GameSettings> LoadSettingsAsync();
        Task SaveSettingsAsync(GameSettings settings);
        Task<List<GameSession>> LoadSessionHistoryAsync();
        Task SaveSessionAsync(GameSession session);
        Task<bool> IsBackendAvailableAsync();
        Task SyncWithBackendAsync();
    }

    public class GameStorageService : IGameStorageService
    {
        private readonly IStorageService _localStorage;
        private readonly IApiService _apiService;
        private readonly JsonSerializerOptions _jsonOptions;

        public GameStorageService(IStorageService localStorage, IApiService apiService)
        {
            _localStorage = localStorage;
            _apiService = apiService;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<GameSettings> LoadSettingsAsync()
        {
            try
            {
                // Try to load from backend first if available
                if (await IsBackendAvailableAsync())
                {
                    var backendSettings = await _apiService.GetSettingsAsync();
                    if (backendSettings != null)
                    {
                        // Also save to local storage as backup
                        await _localStorage.SetItemAsync(StorageKeys.GameSettings, backendSettings);
                        return backendSettings;
                    }
                }

                // Fallback to local storage
                var localSettings = await _localStorage.GetItemAsync<GameSettings>(StorageKeys.GameSettings);
                return localSettings ?? new GameSettings();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
                return new GameSettings();
            }
        }

        public async Task SaveSettingsAsync(GameSettings settings)
        {
            try
            {
                // Save to local storage first
                await _localStorage.SetItemAsync(StorageKeys.GameSettings, settings);

                // Try to sync with backend if available
                if (await IsBackendAvailableAsync())
                {
                    await _apiService.SaveSettingsAsync(settings);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public async Task<List<GameSession>> LoadSessionHistoryAsync()
        {
            try
            {
                var sessions = await _localStorage.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory);
                return sessions ?? new List<GameSession>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading session history: {ex.Message}");
                return new List<GameSession>();
            }
        }

        public async Task SaveSessionAsync(GameSession session)
        {
            try
            {
                var sessions = await LoadSessionHistoryAsync();
                sessions.Add(session);

                // Keep only last 100 sessions to avoid storage bloat
                if (sessions.Count > 100)
                {
                    sessions = sessions.Skip(sessions.Count - 100).ToList();
                }

                await _localStorage.SetItemAsync(StorageKeys.SessionHistory, sessions);

                // Try to sync progress with backend
                if (await IsBackendAvailableAsync())
                {
                    var progressData = new ProgressData
                    {
                        Level = session.NBackLevel,
                        Accuracy = session.OverallAccuracy,
                        Sessions = sessions.Count
                    };
                    await _apiService.SaveProgressAsync(progressData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving session: {ex.Message}");
            }
        }

        public async Task<bool> IsBackendAvailableAsync()
        {
            try
            {
                return await _apiService.IsAvailableAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task SyncWithBackendAsync()
        {
            try
            {
                if (!await IsBackendAvailableAsync())
                    return;

                // Sync settings
                var backendSettings = await _apiService.GetSettingsAsync();
                if (backendSettings != null)
                {
                    await _localStorage.SetItemAsync(StorageKeys.GameSettings, backendSettings);
                }

                // Sync progress
                var backendProgress = await _apiService.GetProgressAsync();
                if (backendProgress != null)
                {
                    await _localStorage.SetItemAsync(StorageKeys.UserProgress, backendProgress);
                }

                Console.WriteLine("Successfully synced with backend");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error syncing with backend: {ex.Message}");
            }
        }
    }
}