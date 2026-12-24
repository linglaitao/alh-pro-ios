#if !ANDROID
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace ALHProMobile.Services;

/// <summary>iOS 版崩溃记录：写到应用数据目录 logs/ 下。</summary>
public static class CrashCatcher
{
	private static int _installed;
	public static string? LastCrashPath { get; private set; }

	private static string LogDir()
	{
		string dir = Path.Combine(FileSystem.AppDataDirectory, "logs");
		Directory.CreateDirectory(dir);
		return dir;
	}

	public static void Install()
	{
		if (Interlocked.Exchange(ref _installed, 1) == 1) return;
		try { AppDomain.CurrentDomain.UnhandledException += (s, e) => Record("AppDomain.CurrentDomain.UnhandledException", e.ExceptionObject as Exception); } catch { }
		try { TaskScheduler.UnobservedTaskException += (s, e) => Record("TaskScheduler.UnobservedTaskException", e.Exception, markPending: false); } catch { }
	}

	public static void Record(string source, Exception? ex, bool markPending = true, string? extra = null)
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			sb.AppendLine("来源: " + source);
			sb.AppendLine("异常: " + (ex?.ToString() ?? "(null)"));
			if (!string.IsNullOrEmpty(extra)) sb.AppendLine(extra);
			string dir = LogDir();
			string path = Path.Combine(dir, "crash_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".txt");
			File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
			LastCrashPath = path;
			if (markPending)
			{
				try { File.WriteAllText(Path.Combine(dir, "last_crash.txt"), sb.ToString(), new UTF8Encoding(false)); } catch { }
			}
		}
		catch
		{
		}
	}

	public static void ShowLastCrashIfAny()
	{
	}
}
#endif
