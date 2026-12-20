using System;
using System.Threading.Tasks;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using Unity.Notifications.Android;
#endif

public class AndroidNotificationService : INotificationService
{
    private const int ReminderId = 8001;
    private const string ChannelId = "reminders";
    private const bool TestReminder = false;
    public bool IsRequestingPermission { get; private set; }

    public AndroidNotificationService()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel
        {
            Id = ChannelId,
            Name = "Run reminders",
            Description = "One reminder to return to Hell Run",
            Importance = Importance.Default
        });
#endif
        CancelReminder();
    }

    public async Task<bool> RequestPermissionAsync()
    {
        if (IsRequestingPermission) return false;
        IsRequestingPermission = true;
        try
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var request = new PermissionRequest();
            while (request.Status == PermissionStatus.RequestPending) await Task.Yield();
            return request.Status == PermissionStatus.Allowed;
#else
            await Task.CompletedTask;
            Debug.Log("Reminder permission is requested only on Android.");
            return false;
#endif
        }
        finally { IsRequestingPermission = false; }
    }

    public void ScheduleReminder()
    {
        CancelReminder();
        if (IsRequestingPermission || !Services.Settings.RemindersOn) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        if (AndroidNotificationCenter.UserPermissionToPost != PermissionStatus.Allowed) return;
        AndroidNotificationCenter.SendNotificationWithExplicitID(new AndroidNotification
        {
            Title = "Ready for another run?",
            Text = "Your guitar is waiting in Hell.",
            FireTime = TestReminder
                ? DateTime.Now.AddSeconds(10)
                : AwakeHours(DateTime.Now.AddHours(24)),
            SmallIcon = "hell_run_reminder"
        }, ChannelId, ReminderId);
#endif
    }

    public void CancelReminder()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidNotificationCenter.CancelNotification(ReminderId);
#endif
    }

    public static DateTime AwakeHours(DateTime time)
    {
        if (time.Hour < 9) return time.Date.AddHours(9);
        if (time.Hour >= 22) return time.Date.AddDays(1).AddHours(9);
        return time;
    }
}
