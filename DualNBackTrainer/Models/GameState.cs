using DualNBackTrainer.Models;

namespace DualNBackTrainer.Models;

public enum GamePhase
{
    NotStarted,
    Instructions,
    CountDown,
    Playing,
    Paused,
    Finished,
    Results
}

public class GameState
{
    public GamePhase Phase { get; set; } = GamePhase.NotStarted;
    public GameSettings Settings { get; set; } = new();
    public GameSession CurrentSession { get; set; } = new();
    public List<GameSession> SessionHistory { get; set; } = new();
    
    // Current game state
    public int CurrentStimulusIndex { get; set; } = 0;
    public Stimulus? CurrentStimulus { get; set; }
    public DateTime LastStimulusTime { get; set; }
    public bool IsWaitingForResponse { get; set; }
    
    // Real-time feedback
    public string? LastFeedback { get; set; }
    public DateTime? LastFeedbackTime { get; set; }
    
    // Progress tracking
    public int CurrentStreak { get; set; } = 0;
    public int BestStreak { get; set; } = 0;
    public int TotalGamesPlayed { get; set; } = 0;
    public Dictionary<int, int> LevelStats { get; set; } = new(); // Level -> Games played at this level
    
    // User progress
    public bool CanAdvanceLevel => 
        CurrentSession.OverallAccuracy >= Settings.MinAccuracyToAdvance && 
        GetRecentSessionsAtCurrentLevel().Count >= Settings.ConsecutiveSessionsToAdvance &&
        GetRecentSessionsAtCurrentLevel().All(s => s.OverallAccuracy >= Settings.MinAccuracyToAdvance);
    
    private List<GameSession> GetRecentSessionsAtCurrentLevel()
    {
        return SessionHistory
            .Where(s => s.NBackLevel == Settings.NBackLevel)
            .OrderByDescending(s => s.StartTime)
            .Take(Settings.ConsecutiveSessionsToAdvance)
            .ToList();
    }
}
