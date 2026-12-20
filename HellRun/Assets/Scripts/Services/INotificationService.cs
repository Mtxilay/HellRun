using System.Threading.Tasks;

public interface INotificationService
{
    bool IsRequestingPermission { get; }
    Task<bool> RequestPermissionAsync();
    void ScheduleReminder();
    void CancelReminder();
}
