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

/// <summary>Android.OS.Build 的 iOS 占位：字段值都是 iOS 设备信息。</summary>
internal static class Build
{
	public const string Board = "iPhone";
	public const string Brand = "Apple";
	public const string Device = "iPhone";
	public const string Fingerprint = "Apple-iOS";
	public const string Hardware = "iPhone";
	public const string Manufacturer = "Apple";
	public const string Model = "iPhone";
	public const string Product = "iPhone";
	public const string SocManufacturer = "Apple";
	public const string SocModel = "Apple";

	public static readonly System.Collections.Generic.IList<string> SupportedAbis = new System.Collections.Generic.List<string> { "arm64" };

	public static class VERSION
	{
		public static string Release = "iOS";
#if IOS
		public static int SdkInt = (int)Foundation.NSProcessInfo.ProcessInfo.OperatingSystemVersion.MajorVersion;
#else
		public static int SdkInt = 0;
#endif
	}
}
#endif
