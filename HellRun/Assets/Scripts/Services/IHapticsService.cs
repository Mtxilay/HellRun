public enum Haptic { Collect, Upgrade, Unlock }

public interface IHapticsService
{
    void Play(Haptic kind);
}
