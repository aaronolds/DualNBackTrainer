using Microsoft.JSInterop;

namespace DualNBackTrainer.Services;

public interface IAudioService
{
    Task InitializeAsync();
    Task PlayLetterAsync(string letter);
    Task SetVolumeAsync(double volume);
    Task<bool> IsAudioSupportedAsync();
}

public class AudioService : IAudioService
{
    private readonly IJSRuntime _jsRuntime;
    private bool _isInitialized = false;

    public AudioService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized) return;

        try
        {
            // Initialize audio service - no audio files needed, using speech synthesis
            await _jsRuntime.InvokeVoidAsync("audioService.initialize", new object());
            _isInitialized = true;
            Console.WriteLine("Audio service initialized successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Audio service initialization failed: {ex.Message}");
            // Don't throw - allow the game to continue without audio
        }
    }

    public async Task PlayLetterAsync(string letter)
    {
        if (!_isInitialized)
            await InitializeAsync();

        try
        {
            await _jsRuntime.InvokeVoidAsync("audioService.playLetter", letter.ToUpper());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error playing letter {letter}: {ex.Message}");
            // Don't throw - allow the game to continue
        }
    }

    public async Task SetVolumeAsync(double volume)
    {
        if (!_isInitialized)
            await InitializeAsync();

        try
        {
            await _jsRuntime.InvokeVoidAsync("audioService.setVolume", Math.Clamp(volume, 0.0, 1.0));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting volume: {ex.Message}");
        }
    }

    public async Task<bool> IsAudioSupportedAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("audioService.isSupported");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking audio support: {ex.Message}");
            return false;
        }
    }
}
