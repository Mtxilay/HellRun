public interface ISettingsService
{
    bool VibrationOn { get; set; }
    float MusicVolume { get; set; }
    float SfxVolume { get; set; }
    bool AnalyticsEnabled { get; set; }
    bool RemindersOn { get; set; }
    bool ReminderPromptShown { get; set; }
}
