public interface IAnalyticsService
{
    void SetConsent(bool enabled);
    void RunStarted(int guitarId, int damageLevel, int durabilityLevel);
    void RunEnded(int durationSec, int kills, int crystals, string reason);
    void ShopOpened(string source);
    void UpgradeBought(int guitarId, string type, int level, int price, int crystalsLeft);
    void ConfigAssigned(string assignmentId, float speedGrowth);
}
