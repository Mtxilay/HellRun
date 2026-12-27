using System.Threading.Tasks;

public interface ISaveService
{
    int GetInt(string key, int fallback = 0);
    void SetInt(string key, int value);
    Task LoadAsync();
    Task FlushAsync();
    void SaveNow();
    void SaveRunCrystals(int crystals);
    void CompleteRun(bool awardCrystals);
    bool ClaimAdReward(int crystals, System.DateTime rewardTimeUtc, int waitingTimeSeconds);
}


