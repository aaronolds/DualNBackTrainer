namespace DualNBackTrainer.Models;

public class Stimulus
{
    public string AudioLetter { get; set; } = string.Empty;
    public int VisualPosition { get; set; } = -1; // -1 means no visual stimulus
    public DateTime Timestamp { get; set; }
    public bool IsAudioMatch { get; set; }
    public bool IsVisualMatch { get; set; }
    public bool UserPressedAudio { get; set; }
    public bool UserPressedVisual { get; set; }
    public int SequenceIndex { get; set; }
}

public class GameSession
{
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int NBackLevel { get; set; }
    public List<Stimulus> Stimuli { get; set; } = new();
    public int AudioCorrect { get; set; }
    public int AudioIncorrect { get; set; }
    public int VisualCorrect { get; set; }
    public int VisualIncorrect { get; set; }
    public double AudioAccuracy => AudioCorrect + AudioIncorrect > 0 ? 
        (double)AudioCorrect / (AudioCorrect + AudioIncorrect) * 100 : 0;
    public double VisualAccuracy => VisualCorrect + VisualIncorrect > 0 ? 
        (double)VisualCorrect / (VisualCorrect + VisualIncorrect) * 100 : 0;
    public double OverallAccuracy => 
        (AudioCorrect + VisualCorrect) / (double)(AudioCorrect + AudioIncorrect + VisualCorrect + VisualIncorrect) * 100;
}
