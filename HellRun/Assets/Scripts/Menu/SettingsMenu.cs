using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Services.Authentication;
using Unity.Services.Core;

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
    [SerializeField] private TMP_Text playerIdText;
    [SerializeField] private TMP_Text syncStatusText;
    [SerializeField] private GameObject accountForm;
    [SerializeField] private GameObject accountHint;
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button createAccountButton;
    [SerializeField] private Button signInButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button backButton;
    [SerializeField] private RectTransform mixPanel;
    [SerializeField] private Toggle analyticsToggle;

    private ISettingsService settings;
    private float previousTimeScale;
    private bool inputWasEnabled;
    private bool isOpen;
    private bool accountBusy;

    private void Start()
    {
        settings = Services.Settings ?? new SettingsService(new PlayerPrefsSaveService());
        if (analyticsToggle != null)
        {
            analyticsToggle.SetIsOnWithoutNotify(settings.AnalyticsEnabled);
            analyticsToggle.onValueChanged.AddListener(SetAnalyticsConsent);
        }
        musicSlider.SetValueWithoutNotify(settings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(settings.SfxVolume);
        SetMusicVolume(musicSlider.value);
        SetSfxVolume(sfxSlider.value);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        createAccountButton.onClick.AddListener(CreateAccount);
        signInButton.onClick.AddListener(SignIn);
        resumeButton.onClick.AddListener(Close);
        backButton.onClick.AddListener(BackToMenu);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null) musicSource.volume = Mathf.Clamp01(volume);
        musicValue.text = $"{Mathf.RoundToInt(volume * 100)}%";
    }

    public void SetAnalyticsConsent(bool enabled)
    {
        settings.AnalyticsEnabled = enabled;
        Services.Analytics?.SetConsent(enabled);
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
        bool home = SceneManager.GetActiveScene().name == "Home";
        playerIdText.rectTransform.anchoredPosition = new Vector2(0, home ? -1335 : -840);
        syncStatusText.rectTransform.anchoredPosition = new Vector2(0, home ? -1235 : -925);
        mixPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, home ? 1900 : 1360);
        Canvas.ForceUpdateCanvases();
        Vector2 available = ((RectTransform)panel.transform).rect.size;
        float scale = Mathf.Min(available.x * 0.9f / mixPanel.rect.width, available.y * 0.94f / mixPanel.rect.height);
        mixPanel.localScale = Vector3.one * scale;
        accountForm.SetActive(home);
        accountHint.SetActive(!home);
        RefreshBackend();
    }

    public void Close()
    {
        if (!isOpen || accountBusy) return;
        settings.MusicVolume = musicSlider.value;
        settings.SfxVolume = sfxSlider.value;
        panel.SetActive(false);
        Resume();
    }

    public void BackToMenu()
    {
        if (accountBusy) return;
        Close();
        screenFlow.LoadHome();
    }

    private void RefreshBackend()
    {
        string id = UgsService.PlayerId;
        playerIdText.text = string.IsNullOrEmpty(id) ? "ID: offline" : $"ID: {id}";
        syncStatusText.text = Services.Save is CloudSaveService cloud ? cloud.Status : UgsService.Status;
    }

    public async void CreateAccount() => await ChangeAccountAsync(true);
    public async void SignIn() => await ChangeAccountAsync(false);

    private async System.Threading.Tasks.Task ChangeAccountAsync(bool create)
    {
        if (accountBusy || Services.Save == null) return;
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        if (!Regex.IsMatch(username, @"^[A-Za-z0-9.@_-]{3,20}$"))
        {
            syncStatusText.text = "Username: 3-20 letters, numbers or . - @ _";
            return;
        }
        if (password.Length < 8 || password.Length > 30 ||
            !password.Any(char.IsUpper) || !password.Any(char.IsLower) ||
            !password.Any(char.IsDigit) || !password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c)))
        {
            syncStatusText.text = "Password: 8-30 chars with A, a, 1 and a symbol.";
            return;
        }
        accountBusy = true;
        createAccountButton.interactable = signInButton.interactable = resumeButton.interactable = backButton.interactable = false;
        syncStatusText.text = create ? "CREATING ACCOUNT..." : "RESTORING PROGRESS...";
        try
        {
            await Services.Save.FlushAsync();
            if (Services.Save is CloudSaveService previous) await previous.SyncCompletion;
            if (create) await UgsService.LinkAccountAsync(username, password);
            else await UgsService.SignInAsync(username, password);
            await Services.Save.LoadAsync();
            if (Services.Save is CloudSaveService current)
            {
                await current.SyncCompletion;
                if (!current.LastSyncSucceeded) throw new InvalidOperationException("Account connected. Cloud restore unavailable; retry when online.");
            }
            passwordInput.text = "";
            accountBusy = false;
            Close();
            screenFlow.LoadHome();
        }
        catch (Exception e)
        {
            if (this != null)
            {
                RefreshBackend();
                syncStatusText.text = AccountError(e, create);
            }
        }
        finally
        {
            accountBusy = false;
            if (this != null)
                createAccountButton.interactable = signInButton.interactable = resumeButton.interactable = backButton.interactable = true;
        }
    }

    private static string AccountError(Exception error, bool create)
    {
        if (!UgsService.IsOnline) return "Offline. Connect and try again.";
        if (error is AuthenticationException auth &&
            (auth.ErrorCode == AuthenticationErrorCodes.AccountAlreadyLinked ||
             auth.ErrorCode == AuthenticationErrorCodes.AccountLinkLimitExceeded))
            return "Already linked. Use Sign In.";
        if (error is RequestFailedException request && request.ErrorCode == CommonErrorCodes.InvalidToken)
            return "Check your username and password.";
        if (error is InvalidOperationException) return "Cloud restore failed. Try again.";
        return create ? "Couldn't create account. Try another username." : "Sign-in failed. Check your details.";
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
        if (analyticsToggle != null) analyticsToggle.onValueChanged.RemoveListener(SetAnalyticsConsent);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
        if (createAccountButton != null) createAccountButton.onClick.RemoveListener(CreateAccount);
        if (signInButton != null) signInButton.onClick.RemoveListener(SignIn);
        if (resumeButton != null) resumeButton.onClick.RemoveListener(Close);
        if (backButton != null) backButton.onClick.RemoveListener(BackToMenu);
    }
}
