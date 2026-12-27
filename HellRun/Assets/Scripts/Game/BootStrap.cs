using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootStrap : MonoBehaviour
{
    [SerializeField] private EconomyConfig economyConfig;
    [SerializeField] private GuitarData[] guitars = System.Array.Empty<GuitarData>();
    [SerializeField] private TMPro.TMP_Text loadingText;
    private bool ready;
    private bool backgrounded;

    private async void Start()
    {
        DontDestroyOnLoad(gameObject);
        gameObject.AddComponent<TimeManager>();
        Services.Settings = new SettingsService(new PlayerPrefsSaveService());
#if UNITY_ANDROID && !UNITY_EDITOR
        Services.Haptics = new AndroidHaptics();
#else
        Services.Haptics = new LogHaptics();
#endif
        Services.Notifications = new AndroidNotificationService();
        Services.Analytics = new UgsAnalytics();
        Services.Analytics.SetConsent(Services.Settings.AnalyticsEnabled);
        Services.Save = new CloudSaveService(guitars.Where(g => g != null).Select(g => g.guitarID));
        var config = new ScriptableObjectConfigService(economyConfig);
        Services.Config = config;
        if (loadingText != null) loadingText.text = "Connecting...";
        bool online = await UgsService.StartAsync();
        if (online)
        {
            if (loadingText != null) loadingText.text = "Loading save...";
            await Task.WhenAll(Services.Save.LoadAsync(), config.LoadAsync());
        }
        Services.Analytics.ConfigAssigned(config.AssignmentId, config.RunSpeedGrowth);
#if UNITY_ANDROID && !UNITY_EDITOR
        Services.Ads = gameObject.AddComponent<AdMobAdsService>();
#else
        Services.Ads = gameObject.AddComponent<DummyAdsService>();
#endif
        Services.Ads.InitializeAds();
        ready = true;
        SceneManager.LoadScene("Home");
    }

    private async void OnApplicationFocus(bool focused)
    {
        if (!ready) return;
        if (!focused) SaveCheckpoint();
        else
        {
            Services.Notifications.CancelReminder();
            await Services.Save.LoadAsync();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (!ready) return;
        if (paused)
        {
            SaveCheckpoint();
            if (!backgrounded) Services.Notifications.ScheduleReminder();
        }
        else Services.Notifications.CancelReminder();
        backgrounded = paused;
    }

    private void SaveCheckpoint()
    {
        FindAnyObjectByType<RunCrystalCounter>()?.SaveCheckpoint();
        Services.Save.SaveNow();
    }

    private void OnDestroy()
    {
        if (Services.Haptics is System.IDisposable disposable) disposable.Dispose();
    }
}
