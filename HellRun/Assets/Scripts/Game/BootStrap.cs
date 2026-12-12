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

    private async void Start()
    {
        DontDestroyOnLoad(gameObject);
        Services.Settings = new SettingsService(new PlayerPrefsSaveService());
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
        ready = true;
        SceneManager.LoadScene("Home");
    }

    private async void OnApplicationFocus(bool focused)
    {
        if (focused && ready) await Services.Save.LoadAsync();
    }
}
