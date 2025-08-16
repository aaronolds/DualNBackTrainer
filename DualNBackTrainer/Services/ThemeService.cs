using Microsoft.JSInterop;

namespace DualNBackTrainer.Services;

public interface IThemeService
{
    string CurrentTheme { get; }
    event Action<string>? ThemeChanged;
    Task<string> GetThemeAsync();
    Task SetThemeAsync(string theme);
    IEnumerable<ThemeInfo> GetAvailableThemes();
}

public record ThemeInfo(string Key, string DisplayName, string Description);

public class ThemeService : IThemeService
{
    private readonly IJSRuntime _jsRuntime;
    private string _currentTheme = "light";
    
    public event Action<string>? ThemeChanged;
    
    public string CurrentTheme => _currentTheme;

    private readonly List<ThemeInfo> _availableThemes = new()
    {
        new("light", "Light", "Clean and bright theme for daytime use"),
        new("dark", "Dark", "Easy on the eyes for low-light environments"),
        new("neon", "Neon", "Cyberpunk-inspired theme with glowing effects"),
        new("hotdog", "Hot Dog Stand", "Retro Windows 3.1 nostalgia theme")
    };

    public ThemeService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<string> GetThemeAsync()
    {
        try
        {
            var storedTheme = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "dual-n-back-theme");
            if (!string.IsNullOrEmpty(storedTheme) && _availableThemes.Any(t => t.Key == storedTheme))
            {
                _currentTheme = storedTheme;
                await ApplyThemeAsync(_currentTheme);
            }
            else
            {
                await SetThemeAsync("light"); // Default theme
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading theme: {ex.Message}");
            _currentTheme = "light";
        }
        
        return _currentTheme;
    }

    public async Task SetThemeAsync(string theme)
    {
        if (!_availableThemes.Any(t => t.Key == theme))
        {
            throw new ArgumentException($"Theme '{theme}' is not available");
        }

        _currentTheme = theme;
        
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "dual-n-back-theme", theme);
            await ApplyThemeAsync(theme);
            ThemeChanged?.Invoke(theme);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting theme: {ex.Message}");
        }
    }

    public IEnumerable<ThemeInfo> GetAvailableThemes()
    {
        return _availableThemes;
    }

    private async Task ApplyThemeAsync(string theme)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("applyTheme", theme);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error applying theme: {ex.Message}");
        }
    }
}