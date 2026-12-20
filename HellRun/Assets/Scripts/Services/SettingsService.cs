using UnityEngine;

public class SettingsService : ISettingsService
{
    private readonly ISaveService save;

    public SettingsService(ISaveService save)
    {
        this.save = save;
    }

    public bool VibrationOn
    {
        get => save.GetInt("vibrationOn", 1) != 0;
        set => save.SetInt("vibrationOn", value ? 1 : 0);
    }

    public bool AnalyticsEnabled
    {
        get => save.GetInt("analyticsEnabled") != 0;
        set => save.SetInt("analyticsEnabled", value ? 1 : 0);
    }

    public bool RemindersOn
    {
        get => save.GetInt("remindersOn") != 0;
        set => save.SetInt("remindersOn", value ? 1 : 0);
    }

    public bool ReminderPromptShown
    {
        get => save.GetInt("reminderPromptShown") != 0;
        set => save.SetInt("reminderPromptShown", value ? 1 : 0);
    }

    public float MusicVolume
    {
        get => Mathf.Clamp01(save.GetInt("musicVolume", 166) / 1000f);
        set => save.SetInt("musicVolume", Mathf.RoundToInt(Mathf.Clamp01(value) * 1000));
    }

    public float SfxVolume
    {
        get => Mathf.Clamp01(save.GetInt("sfxVolume", 200) / 1000f);
        set => save.SetInt("sfxVolume", Mathf.RoundToInt(Mathf.Clamp01(value) * 1000));
    }
}
