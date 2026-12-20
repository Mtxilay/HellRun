using UnityEngine;
using System.Threading.Tasks;
public class PlayerPrefsSaveService : ISaveService
{
    public Task LoadAsync() => Task.CompletedTask;
    public Task FlushAsync() => Task.CompletedTask;
    public void SaveNow() => PlayerPrefs.Save();
    public void SaveRunCrystals(int crystals)
    {
        PlayerPrefs.SetInt("HellRun.LocalRunCrystals", Mathf.Max(0, crystals));
        PlayerPrefs.SetInt("HellRun.LocalRunActive", 1);
        PlayerPrefs.Save();
    }
    public void CompleteRun(bool awardCrystals)
    {
        if (PlayerPrefs.GetInt("HellRun.LocalRunActive") == 0) return;
        if (awardCrystals)
            PlayerPrefs.SetInt("crystals", GetInt("crystals") + PlayerPrefs.GetInt("HellRun.LocalRunCrystals"));
        PlayerPrefs.DeleteKey("HellRun.LocalRunCrystals");
        PlayerPrefs.DeleteKey("HellRun.LocalRunActive");
        PlayerPrefs.Save();
    }
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);
    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();                  // write now: the phone may close us any time
    }
}
