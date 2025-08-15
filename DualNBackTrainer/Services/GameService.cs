using DualNBackTrainer.Models;
using System.Timers;

namespace DualNBackTrainer.Services;

public interface IGameService
{
    GameState State { get; }
    event Action<GameState>? StateChanged;
    event Action<Stimulus>? StimulusPresented;
    event Action<string>? FeedbackReceived;
    
    Task InitializeAsync();
    Task StartGameAsync();
    Task PauseGameAsync();
    Task ResumeGameAsync();
    Task StopGameAsync();
    Task OnAudioResponseAsync();
    Task OnVisualResponseAsync();
    Task SaveProgressAsync();
    Task LoadProgressAsync();
}

public class GameService : IGameService, IDisposable
{
    private readonly IAudioService _audioService;
    private readonly IStorageService _storageService;
    private readonly Random _random = new();
    private System.Timers.Timer? _gameTimer;
    private bool _isDisposed = false;

    public GameState State { get; private set; } = new();
    
    public event Action<GameState>? StateChanged;
    public event Action<Stimulus>? StimulusPresented;
    public event Action<string>? FeedbackReceived;

    public GameService(IAudioService audioService, IStorageService storageService)
    {
        _audioService = audioService;
        _storageService = storageService;
    }

    public async Task InitializeAsync()
    {
        await _audioService.InitializeAsync();
        await LoadProgressAsync();
        
        // Initialize timer
        _gameTimer = new System.Timers.Timer();
        _gameTimer.Elapsed += OnTimerElapsed;
        _gameTimer.AutoReset = false;
        
        StateChanged?.Invoke(State);
    }

    public async Task StartGameAsync()
    {
        State.Phase = GamePhase.Playing;
        State.CurrentSession = new GameSession
        {
            StartTime = DateTime.Now,
            NBackLevel = State.Settings.NBackLevel
        };
        State.CurrentStimulusIndex = 0;
        
        GenerateSequence();
        await PresentNextStimulusAsync();
        
        StateChanged?.Invoke(State);
    }

    public async Task PauseGameAsync()
    {
        if (State.Phase == GamePhase.Playing)
        {
            _gameTimer?.Stop();
            State.Phase = GamePhase.Paused;
            StateChanged?.Invoke(State);
        }
    }

    public async Task ResumeGameAsync()
    {
        if (State.Phase == GamePhase.Paused)
        {
            State.Phase = GamePhase.Playing;
            await PresentNextStimulusAsync();
            StateChanged?.Invoke(State);
        }
    }

    public async Task StopGameAsync()
    {
        _gameTimer?.Stop();
        State.Phase = GamePhase.Finished;
        State.CurrentSession.EndTime = DateTime.Now;
        
        CalculateSessionResults();
        State.SessionHistory.Add(State.CurrentSession);
        
        await SaveProgressAsync();
        StateChanged?.Invoke(State);
    }

    public async Task OnAudioResponseAsync()
    {
        if (State.Phase != GamePhase.Playing || State.CurrentStimulus == null) return;

        State.CurrentStimulus.UserPressedAudio = true;
        await ProcessResponseAsync();
    }

    public async Task OnVisualResponseAsync()
    {
        if (State.Phase != GamePhase.Playing || State.CurrentStimulus == null) return;

        State.CurrentStimulus.UserPressedVisual = true;
        await ProcessResponseAsync();
    }

    private async Task ProcessResponseAsync()
    {
        if (State.CurrentStimulus == null) return;

        // Check audio response
        if (State.Settings.AudioEnabled)
        {
            bool audioCorrect = State.CurrentStimulus.UserPressedAudio == State.CurrentStimulus.IsAudioMatch;
            if (audioCorrect)
                State.CurrentSession.AudioCorrect++;
            else
                State.CurrentSession.AudioIncorrect++;
        }

        // Check visual response
        if (State.Settings.VisualEnabled)
        {
            bool visualCorrect = State.CurrentStimulus.UserPressedVisual == State.CurrentStimulus.IsVisualMatch;
            if (visualCorrect)
                State.CurrentSession.VisualCorrect++;
            else
                State.CurrentSession.VisualIncorrect++;
        }

        // Provide feedback if enabled
        if (State.Settings.ShowFeedback)
        {
            var feedback = GenerateFeedback(State.CurrentStimulus);
            State.LastFeedback = feedback;
            State.LastFeedbackTime = DateTime.Now;
            FeedbackReceived?.Invoke(feedback);
        }
    }

    private void GenerateSequence()
    {
        State.CurrentSession.Stimuli.Clear();
        
        for (int i = 0; i < State.Settings.SequenceLength; i++)
        {
            var stimulus = new Stimulus
            {
                SequenceIndex = i,
                Timestamp = DateTime.Now.AddMilliseconds(i * (State.Settings.StimulusDisplayTime + State.Settings.InterStimulusInterval))
            };

            // Generate audio stimulus
            if (State.Settings.AudioEnabled)
            {
                stimulus.AudioLetter = State.Settings.AudioStimuli[_random.Next(State.Settings.AudioStimuli.Length)];
                
                // Check for n-back match
                if (i >= State.Settings.NBackLevel)
                {
                    var nBackStimulus = State.CurrentSession.Stimuli[i - State.Settings.NBackLevel];
                    stimulus.IsAudioMatch = stimulus.AudioLetter == nBackStimulus.AudioLetter;
                }
            }

            // Generate visual stimulus (for future implementation)
            if (State.Settings.VisualEnabled)
            {
                stimulus.VisualPosition = _random.Next(State.Settings.GridSize * State.Settings.GridSize);
                
                // Check for n-back match
                if (i >= State.Settings.NBackLevel)
                {
                    var nBackStimulus = State.CurrentSession.Stimuli[i - State.Settings.NBackLevel];
                    stimulus.IsVisualMatch = stimulus.VisualPosition == nBackStimulus.VisualPosition;
                }
            }

            State.CurrentSession.Stimuli.Add(stimulus);
        }
    }

    private async Task PresentNextStimulusAsync()
    {
        if (State.CurrentStimulusIndex >= State.CurrentSession.Stimuli.Count)
        {
            await StopGameAsync();
            return;
        }

        State.CurrentStimulus = State.CurrentSession.Stimuli[State.CurrentStimulusIndex];
        State.IsWaitingForResponse = true;

        // Present audio stimulus
        if (State.Settings.AudioEnabled && !string.IsNullOrEmpty(State.CurrentStimulus.AudioLetter))
        {
            await _audioService.PlayLetterAsync(State.CurrentStimulus.AudioLetter);
        }

        // Notify UI of stimulus presentation
        StimulusPresented?.Invoke(State.CurrentStimulus);

        // Schedule next stimulus
        _gameTimer?.Stop();
        _gameTimer!.Interval = State.Settings.StimulusDisplayTime + State.Settings.InterStimulusInterval;
        _gameTimer.Start();

        State.CurrentStimulusIndex++;
        StateChanged?.Invoke(State);
    }

    private async void OnTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        State.IsWaitingForResponse = false;
        await PresentNextStimulusAsync();
    }

    private string GenerateFeedback(Stimulus stimulus)
    {
        var feedback = new List<string>();

        if (State.Settings.AudioEnabled)
        {
            if (stimulus.IsAudioMatch && stimulus.UserPressedAudio)
                feedback.Add("Audio: ✓ Correct match!");
            else if (stimulus.IsAudioMatch && !stimulus.UserPressedAudio)
                feedback.Add("Audio: ✗ Missed match");
            else if (!stimulus.IsAudioMatch && stimulus.UserPressedAudio)
                feedback.Add("Audio: ✗ False positive");
            else
                feedback.Add("Audio: ✓ Correct");
        }

        if (State.Settings.VisualEnabled)
        {
            if (stimulus.IsVisualMatch && stimulus.UserPressedVisual)
                feedback.Add("Visual: ✓ Correct match!");
            else if (stimulus.IsVisualMatch && !stimulus.UserPressedVisual)
                feedback.Add("Visual: ✗ Missed match");
            else if (!stimulus.IsVisualMatch && stimulus.UserPressedVisual)
                feedback.Add("Visual: ✗ False positive");
            else
                feedback.Add("Visual: ✓ Correct");
        }

        return string.Join(" | ", feedback);
    }

    private void CalculateSessionResults()
    {
        State.TotalGamesPlayed++;
        
        if (!State.LevelStats.ContainsKey(State.Settings.NBackLevel))
            State.LevelStats[State.Settings.NBackLevel] = 0;
        
        State.LevelStats[State.Settings.NBackLevel]++;
        
        // Update streaks
        if (State.CurrentSession.OverallAccuracy >= State.Settings.MinAccuracyToAdvance)
        {
            State.CurrentStreak++;
            State.BestStreak = Math.Max(State.BestStreak, State.CurrentStreak);
        }
        else
        {
            State.CurrentStreak = 0;
        }
    }

    public async Task SaveProgressAsync()
    {
        try
        {
            await _storageService.SetItemAsync(StorageKeys.GameSettings, State.Settings);
            await _storageService.SetItemAsync(StorageKeys.SessionHistory, State.SessionHistory);
            
            var progress = new
            {
                State.CurrentStreak,
                State.BestStreak,
                State.TotalGamesPlayed,
                State.LevelStats
            };
            await _storageService.SetItemAsync(StorageKeys.UserProgress, progress);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving progress: {ex.Message}");
        }
    }

    public async Task LoadProgressAsync()
    {
        try
        {
            var settings = await _storageService.GetItemAsync<GameSettings>(StorageKeys.GameSettings);
            if (settings != null)
                State.Settings = settings;

            var history = await _storageService.GetItemAsync<List<GameSession>>(StorageKeys.SessionHistory);
            if (history != null)
                State.SessionHistory = history;

            var progress = await _storageService.GetItemAsync<dynamic>(StorageKeys.UserProgress);
            if (progress != null)
            {
                // Note: This would need proper deserialization in a real implementation
                // For now, we'll keep the default values
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading progress: {ex.Message}");
        }
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            _gameTimer?.Dispose();
            _isDisposed = true;
        }
    }
}
