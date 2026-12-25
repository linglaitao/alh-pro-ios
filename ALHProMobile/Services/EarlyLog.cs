using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ALHProMobile.Services;

/// <summary>
/// 最早期的日志：Program.Main 第一行就能落盘。
/// iOS 下同时写 Documents/logs、Library/logs、tmp 三处，并回显到 stdout（可被 simctl/设备 syslog 捕获）。
/// </summary>
public static class EarlyLog
{
	private static readonly object Gate = new object();
	private static int _installed;
	private static int _firstChanceCount;

	public static IEnumerable<string> DirCandidates()
	{
		string docs = null;
		string lib = null;
		string tmp = null;
		try { docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
		try { lib = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); } catch { }
		try { tmp = Path.GetTempPath(); } catch { }
		if (!string.IsNullOrEmpty(docs)) yield return Path.Combine(docs, "logs");
		if (!string.IsNullOrEmpty(lib)) yield return Path.Combine(lib, "logs");
		if (!string.IsNullOrEmpty(tmp)) yield return Path.Combine(tmp, "alh-logs");
	}

	public static void Write(string msg)
	{
#if !ANDROID
		string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\n";
		try { Console.WriteLine("[ALH] " + msg); } catch { }
		lock (Gate)
		{
			foreach (string d in DirCandidates())
			{
				try
				{
					Directory.CreateDirectory(d);
					File.AppendAllText(Path.Combine(d, "startup.log"), line, new UTF8Encoding(false));
				}
				catch
				{
				}
			}
		}
#endif
	}

	public static void Install()
	{
#if !ANDROID
		if (Interlocked.Exchange(ref _installed, 1) == 1) return;
		try
		{
			AppDomain.CurrentDomain.UnhandledException += (s, e) =>
				Write("!! AppDomain.UnhandledException: " + (e.ExceptionObject?.ToString() ?? "(null)"));
		}
		catch { }
		try
		{
			AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
			{
				int n = Interlocked.Increment(ref _firstChanceCount);
				if (n > 120) return;
				string st = e.Exception.StackTrace ?? "";
				if (st.Length > 600) st = st.Substring(0, 600);
				Write(".. FirstChance #" + n + " " + e.Exception.GetType().FullName + ": " + e.Exception.Message + "\n" + st);
			};
		}
		catch { }
		try
		{
			TaskScheduler.UnobservedTaskException += (s, e) => Write("!! UnobservedTaskException: " + e.Exception);
		}
		catch { }
#endif
	}
}
