public class RunStartedEvent : Unity.Services.Analytics.Event
{
    public RunStartedEvent(int guitarId, int damageLevel, int durabilityLevel, string assignmentId, float speedGrowth)
        : base("run_started")
    {
        SetParameter("guitar_id", guitarId);
        SetParameter("damage_level", damageLevel);
        SetParameter("durability_level", durabilityLevel);
        SetParameter("assignment_id", assignmentId);
        SetParameter("run_speed_growth", speedGrowth);
    }
}

public class RunEndedEvent : Unity.Services.Analytics.Event
{
    public RunEndedEvent(int durationSec, int kills, int crystals, string assignmentId, float speedGrowth, string reason)
        : base("run_ended")
    {
        SetParameter("duration_sec", durationSec);
        SetParameter("monsters_killed", kills);
        SetParameter("crystals_collected", crystals);
        SetParameter("end_reason", reason);
        SetParameter("assignment_id", assignmentId);
        SetParameter("run_speed_growth", speedGrowth);
    }
}

public class ShopOpenedEvent : Unity.Services.Analytics.Event
{
    public ShopOpenedEvent(string source, string assignmentId, float speedGrowth) : base("shop_opened")
    {
        SetParameter("source", source);
        SetParameter("assignment_id", assignmentId);
        SetParameter("run_speed_growth", speedGrowth);
    }
}

public class UpgradeBoughtEvent : Unity.Services.Analytics.Event
{
    public UpgradeBoughtEvent(int guitarId, string type, int level, int price, int crystalsLeft,
        string assignmentId, float speedGrowth) : base("upgrade_bought")
    {
        SetParameter("guitar_id", guitarId);
        SetParameter("upgrade_type", type);
        SetParameter("upgrade_level", level);
        SetParameter("price", price);
        SetParameter("crystals_left", crystalsLeft);
        SetParameter("assignment_id", assignmentId);
        SetParameter("run_speed_growth", speedGrowth);
    }
}

public class ConfigAssignedEvent : Unity.Services.Analytics.Event
{
    public ConfigAssignedEvent(string assignmentId, float speedGrowth) : base("config_assigned")
    {
        SetParameter("assignment_id", assignmentId);
        SetParameter("run_speed_growth", speedGrowth);
    }
}
