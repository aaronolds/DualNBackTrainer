namespace DualNBackTrainer.Models;

public class GameSettings
{
    public int NBackLevel { get; set; } = 2;
    public int SequenceLength { get; set; } = 20;
    public int StimulusDisplayTime { get; set; } = 500; // milliseconds
    public int InterStimulusInterval { get; set; } = 2500; // milliseconds
    public bool AudioEnabled { get; set; } = true;
    public bool VisualEnabled { get; set; } = true; // Enable dual-modality by default
    public double AudioVolume { get; set; } = 0.7;
    public bool ShowFeedback { get; set; } = true;
    public int MinAccuracyToAdvance { get; set; } = 80; // percentage
    public int ConsecutiveSessionsToAdvance { get; set; } = 3;
    
    // Audio stimuli options
    public string[] AudioStimuli { get; set; } = { "A", "B", "C", "D", "E", "F", "G", "H" };
    
    // Visual grid positions (3x3 grid)
    public int GridSize { get; set; } = 3;
}
