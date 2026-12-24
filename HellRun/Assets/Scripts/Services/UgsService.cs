using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;

public static class UgsService
{
    public const string Environment = "development";
    public const int TimeoutMilliseconds = 4000;
    private static Task<bool> starting;

    public static bool IsOnline => UnityServices.State == ServicesInitializationState.Initialized
        && AuthenticationService.Instance.IsAuthorized;
    public static string PlayerId => IsOnline ? AuthenticationService.Instance.PlayerId
        : PlayerPrefs.GetString("HellRun.LastPlayerId", "");
    public static string Status { get; private set; } = "Offline";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        starting = null;
        Status = "Offline";
    }

    public static async Task<bool> StartAsync()
    {
        if (IsOnline) return true;
        if (Application.internetReachability == NetworkReachability.NotReachable) return false;
        if (starting == null || starting.IsCompleted) starting = StartCoreAsync();
        if (await Task.WhenAny(starting, Task.Delay(TimeoutMilliseconds)) != starting)
        {
            Status = "Offline: connection timed out";
            return false;
        }
        return await starting;
    }

    private static async Task<bool> StartCoreAsync()
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync(new InitializationOptions().SetEnvironmentName(Environment));
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            RememberPlayer();
            return IsOnline;
        }
        catch (Exception e)
        {
            Status = "Offline: sign-in unavailable";
            Debug.LogWarning($"UGS sign-in unavailable: {e.Message}");
            return false;
        }
    }

    public static async Task LinkAccountAsync(string username, string password)
    {
        if (!await StartAsync()) throw new InvalidOperationException("Connect to the internet to create an account.");
        await AuthenticationService.Instance.AddUsernamePasswordAsync(username, password);
        RememberPlayer();
    }

    public static async Task SignInAsync(string username, string password)
    {
        if (!await StartAsync()) throw new InvalidOperationException("Connect to the internet to sign in.");
        AuthenticationService.Instance.SignOut();
        try
        {
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            RememberPlayer();
        }
        catch
        {
            // Keep the previous cached session when the supplied credentials fail.
            await StartAsync();
            throw;
        }
    }

    private static void RememberPlayer()
    {
        if (!IsOnline) return;
        PlayerPrefs.SetString("HellRun.LastPlayerId", AuthenticationService.Instance.PlayerId);
        PlayerPrefs.Save();
        Status = "Online";
    }
}
