using DualNBackTrainer.Models;
using System.Text.Json;
using Microsoft.JSInterop;

namespace DualNBackTrainer.Services;

public interface IUserService
{
    Task<User?> GetCurrentUserAsync();
    Task<bool> LoginAsync(string email, string password);
    Task<bool> RegisterAsync(User user);
    Task<bool> UpdateUserAsync(User user);
    Task LogoutAsync();
    Task<bool> IsLoggedInAsync();
    event Action? OnUserChanged;
}

public class UserService : IUserService
{
    private readonly IJSRuntime _jsRuntime;
    private User? _currentUser;
    private const string USER_STORAGE_KEY = "dual_n_back_user";
    private const string USERS_STORAGE_KEY = "dual_n_back_users";

    public event Action? OnUserChanged;

    public UserService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser != null)
            return _currentUser;

        try
        {
            var userJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", USER_STORAGE_KEY);
            if (!string.IsNullOrEmpty(userJson))
            {
                _currentUser = JsonSerializer.Deserialize<User>(userJson);
                return _currentUser;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting current user: {ex.Message}");
        }

        return null;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            var users = await GetAllUsersAsync();
            var user = users.FirstOrDefault(u => 
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
                u.Password == password); // In production, use proper password hashing

            if (user != null)
            {
                user.LastLogin = DateTime.UtcNow;
                _currentUser = user;
                
                // Update user in storage
                await UpdateUserInStorageAsync(user);
                
                // Set current user
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", 
                    USER_STORAGE_KEY, JsonSerializer.Serialize(user));
                
                OnUserChanged?.Invoke();
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during login: {ex.Message}");
        }

        return false;
    }

    public async Task<bool> RegisterAsync(User user)
    {
        try
        {
            var users = await GetAllUsersAsync();
            
            // Check if user already exists
            if (users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return false; // User already exists
            }

            // Add new user
            users.Add(user);
            await SaveAllUsersAsync(users);
            
            // Auto-login after registration
            _currentUser = user;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", 
                USER_STORAGE_KEY, JsonSerializer.Serialize(user));
            
            OnUserChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during registration: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(User user)
    {
        try
        {
            await UpdateUserInStorageAsync(user);
            _currentUser = user;
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", 
                USER_STORAGE_KEY, JsonSerializer.Serialize(user));
            
            OnUserChanged?.Invoke();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating user: {ex.Message}");
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        _currentUser = null;
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", USER_STORAGE_KEY);
        OnUserChanged?.Invoke();
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var user = await GetCurrentUserAsync();
        return user != null;
    }

    private async Task<List<User>> GetAllUsersAsync()
    {
        try
        {
            var usersJson = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", USERS_STORAGE_KEY);
            if (!string.IsNullOrEmpty(usersJson))
            {
                return JsonSerializer.Deserialize<List<User>>(usersJson) ?? new List<User>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting all users: {ex.Message}");
        }

        return new List<User>();
    }

    private async Task SaveAllUsersAsync(List<User> users)
    {
        try
        {
            var usersJson = JsonSerializer.Serialize(users);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", USERS_STORAGE_KEY, usersJson);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving all users: {ex.Message}");
        }
    }

    private async Task UpdateUserInStorageAsync(User user)
    {
        var users = await GetAllUsersAsync();
        var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
        if (existingUser != null)
        {
            var index = users.IndexOf(existingUser);
            users[index] = user;
            await SaveAllUsersAsync(users);
        }
    }
}