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
    [SerializeField] private TMP_Text versionText;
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
    [SerializeField] private Button remindersButton;
    [SerializeField] private TMP_Text remindersLabel;
    [SerializeField] private GameObject reminderQuestion;
    [SerializeField] private Button reminderYesButton;
    [SerializeField] private Button reminderNoButton;

    private ISettingsService settings;
    private float previousTimeScale;
    private bool inputWasEnabled;
    private bool isOpen;
    private bool accountBusy;
    private bool askingReminderPermission;
    private bool reminderOpenedFromSettings;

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
        if (createAccountButton != null) createAccountButton.onClick.AddListener(CreateAccount);
        if (signInButton != null) signInButton.onClick.AddListener(SignIn);
        if (resumeButton != null) resumeButton.onClick.AddListener(Close);
        if (backButton != null) backButton.onClick.AddListener(BackToMenu);
        if (remindersButton != null) remindersButton.onClick.AddListener(ToggleReminders);
        if (reminderYesButton != null) reminderYesButton.onClick.AddListener(AcceptReminder);
        if (reminderNoButton != null) reminderNoButton.onClick.AddListener(DeclineReminder);
        RefreshReminderLabel();
        if (SceneManager.GetActiveScene().name == "Home" &&
            PlayerPrefs.GetInt("HellRun.ReminderOfferPending") != 0 && !settings.ReminderPromptShown)
            ShowReminderQuestion();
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
        Canvas.ForceUpdateCanvases();
        FitPanel(mixPanel);
        if (accountForm != null) accountForm.SetActive(home);
        if (accountHint != null) accountHint.SetActive(!home);
        RefreshBackend();
    }

    private static void FitPanel(RectTransform content)
    {
        Vector2 available = ((RectTransform)content.parent).rect.size;
        if (available.x <= 0 || available.y <= 0 || content.rect.width <= 0 || content.rect.height <= 0) return;
        float scale = Mathf.Min(1, available.x * 0.92f / content.rect.width,
            available.y * 0.94f / content.rect.height);
        content.localScale = Vector3.one * scale;
        content.anchoredPosition = Vector2.zero;
    }

    private void OnRectTransformDimensionsChange()
    {
        if (!isOpen || mixPanel == null) return;
        FitPanel(mixPanel);
        if (reminderQuestion != null && reminderQuestion.activeSelf)
            FitPanel((RectTransform)reminderQuestion.transform);
    }

    public void Close()
    {
        if (!isOpen || accountBusy || askingReminderPermission) return;
        SavePreferences();
        panel.SetActive(false);
        Resume();
    }

    public void BackToMenu()
    {
        if (accountBusy || askingReminderPermission) return;
        Close();
        screenFlow.LoadHome();
    }

    private void SavePreferences()
    {
        if (settings == null) return;
        settings.MusicVolume = musicSlider.value;
        settings.SfxVolume = sfxSlider.value;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) PauseForInterruption();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PauseForInterruption();
    }

    private void PauseForInterruption()
    {
        if (settings == null) return;
        SavePreferences();
        if (SceneManager.GetActiveScene().name == "Level") Open();
    }

    private void ToggleReminders()
    {
        if (!settings.RemindersOn) ShowReminderQuestion();
        else
        {
            settings.RemindersOn = false;
            Services.Notifications.CancelReminder();
            RefreshReminderLabel();
        }
    }

    public void ShowReminderQuestion()
    {
        if (reminderQuestion == null || askingReminderPermission) return;
        reminderOpenedFromSettings = isOpen;
        Open();
        FitPanel((RectTransform)reminderQuestion.transform);
        mixPanel.gameObject.SetActive(false);
        reminderQuestion.SetActive(true);
    }

    private async void AcceptReminder()
    {
        if (askingReminderPermission) return;
        askingReminderPermission = true;
        reminderYesButton.interactable = reminderNoButton.interactable = false;
        settings.ReminderPromptShown = true;
        try
        {
            settings.RemindersOn = await Services.Notifications.RequestPermissionAsync();
        }
        catch (Exception e)
        {
            settings.RemindersOn = false;
            Debug.LogWarning($"Reminder permission unavailable: {e.Message}");
        }
        finally
        {
            askingReminderPermission = false;
            if (this != null)
            {
                reminderYesButton.interactable = reminderNoButton.interactable = true;
                CloseReminderQuestion();
            }
        }
    }

    private void DeclineReminder()
    {
        settings.ReminderPromptShown = true;
        settings.RemindersOn = false;
        Services.Notifications.CancelReminder();
        CloseReminderQuestion();
    }

    private void CloseReminderQuestion()
    {
        PlayerPrefs.DeleteKey("HellRun.ReminderOfferPending");
        PlayerPrefs.Save();
        reminderQuestion.SetActive(false);
        mixPanel.gameObject.SetActive(true);
        RefreshReminderLabel();
        if (!reminderOpenedFromSettings) Close();
    }

    private void RefreshReminderLabel()
    {
        if (remindersLabel != null) remindersLabel.text = settings.RemindersOn ? "REMINDERS: ON" : "REMINDERS: OFF";
    }

    private void RefreshBackend()
    {
        string id = UgsService.PlayerId;
        if (playerIdText != null) playerIdText.text = string.IsNullOrEmpty(id) ? "ID: offline" : $"ID: {id}";
        if (syncStatusText != null) syncStatusText.text = Services.Save is CloudSaveService cloud ? cloud.Status : UgsService.Status;
        if (versionText != null)
        {
            string buildId = Application.isEditor ? "EDITOR" : Application.buildGUID;
            if (buildId.Length > 8) buildId = buildId.Substring(0, 8);
            versionText.text = $"V{Application.version} | BUILD {buildId.ToUpperInvariant()}";
        }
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
        SetAccountButtonsInteractable(false);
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
                SetAccountButtonsInteractable(true);
        }
    }

    private void SetAccountButtonsInteractable(bool interactable)
    {
        if (createAccountButton != null) createAccountButton.interactable = interactable;
        if (signInButton != null) signInButton.interactable = interactable;
        if (resumeButton != null) resumeButton.interactable = interactable;
        if (backButton != null) backButton.interactable = interactable;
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
        if (remindersButton != null) remindersButton.onClick.RemoveListener(ToggleReminders);
        if (reminderYesButton != null) reminderYesButton.onClick.RemoveListener(AcceptReminder);
        if (reminderNoButton != null) reminderNoButton.onClick.RemoveListener(DeclineReminder);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
        if (createAccountButton != null) createAccountButton.onClick.RemoveListener(CreateAccount);
        if (signInButton != null) signInButton.onClick.RemoveListener(SignIn);
        if (resumeButton != null) resumeButton.onClick.RemoveListener(Close);
        if (backButton != null) backButton.onClick.RemoveListener(BackToMenu);
    }
}
