#if !ANDROID
using System;

namespace ALHProMobile;

/// <summary>iOS 占位：Android 前台服务换成本地空实现，先让编译/出包跑通。</summary>
internal static class JobForegroundService
{
	public static bool WakeLockHeld => false;
	public static bool Attached => false;
	public static bool InForegroundState { get; private set; }
	public static int NotifyCalls { get; private set; }
	public static DateTime LastNotifyAt { get; private set; }
	public static string? LastFailure { get; private set; }

	public static void PauseWakeLock() { }
	public static void ResumeWakeLock() { }
	internal static long NextSessionId() => 0;
	public static void Start(string title) { }
	public static void Start(string title, long session) { }
	public static void StopForSession(long session) { }
	public static void Stop() { }
	public static void Update(string stateText, long owner, string? detail = null) { }
}

internal static class StopJobReceiver
{
	internal static void NotifyResult(string message) { }
}

internal static class SystemClock
{
	public static long ElapsedRealtime() => Environment.TickCount64;
	public static long UptimeMillis() => Environment.TickCount64;
}
#endif
