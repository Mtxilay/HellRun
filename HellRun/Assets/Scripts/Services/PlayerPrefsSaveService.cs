using UnityEngine;
using System.Threading.Tasks;
public class PlayerPrefsSaveService : ISaveService
{
    public Task LoadAsync() => Task.CompletedTask;
    public Task FlushAsync() => Task.CompletedTask;
    public int GetInt(string key, int fallback = 0) => PlayerPrefs.GetInt(key, fallback);
    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();                  // write now: the phone may close us any time
    }
}
