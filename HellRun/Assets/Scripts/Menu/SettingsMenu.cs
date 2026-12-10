using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text musicValue;
    [SerializeField] private TMP_Text sfxValue;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private SwipeDetector playerInput;
    [SerializeField] private ScreenFlow screenFlow;

    private ISettingsService settings;
    private float previousTimeScale;
    private bool inputWasEnabled;
    private bool isOpen;

    private void Start()
    {
        settings = Services.Settings ?? new SettingsService(new PlayerPrefsSaveService());
        musicSlider.SetValueWithoutNotify(settings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
        SetMusicVolume(musicSlider.value);
        SetSfxVolume(sfxSlider.value);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null) musicSource.volume = Mathf.Clamp01(volume);
        musicValue.text = $"{Mathf.RoundToInt(volume * 100)}%";
    }

    public void SetSfxVolume(float volume)
    {
        if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(volume);
        sfxValue.text = $"{Mathf.RoundToInt(volume * 100)}%";
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0;
        if (playerInput != null)
        {
            inputWasEnabled = playerInput.enabled;
            playerInput.enabled = false;
        }
        panel.SetActive(true);
    }

    public void Close()
    {
        if (!isOpen) return;
        settings.MusicVolume = musicSlider.value;
        settings.SfxVolume = sfxSlider.value;
        panel.SetActive(false);
        Resume();
    }

    public void BackToMenu()
    {
        Close();
        screenFlow.LoadHome();
    }

    private void Resume()
    {
        if (!isOpen) return;
        isOpen = false;
        Time.timeScale = previousTimeScale;
        if (playerInput != null) playerInput.enabled = inputWasEnabled;
    }

    private void OnDisable() => Resume();

    private void OnDestroy()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
    }
}
