using UnityEngine;

public interface IConfigService
{
    EconomyConfig Economy { get; }
    float RunSpeedGrowth { get; }
    string AssignmentId { get; }
}
