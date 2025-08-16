using System.ComponentModel.DataAnnotations;

namespace DualNBackTrainer.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
    
    public string FirstName { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime LastLogin { get; set; } = DateTime.UtcNow;
    
    // Game-related profile data
    public int HighestLevel { get; set; } = 2;
    
    public double BestAccuracy { get; set; } = 0.0;
    
    public int TotalGamesPlayed { get; set; } = 0;
    
    public int TotalScore { get; set; } = 0;
    
    public string PreferredTheme { get; set; } = "light";
    
    // Profile picture (base64 encoded or URL)
    public string? ProfilePicture { get; set; }
    
    // Display properties
    public string DisplayName => !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName) 
        ? $"{FirstName} {LastName}" 
        : Username;
    
    public string Initials => !string.IsNullOrEmpty(FirstName) && !string.IsNullOrEmpty(LastName)
        ? $"{FirstName[0]}{LastName[0]}"
        : Username.Length > 0 ? Username[0].ToString().ToUpper() : "U";
}