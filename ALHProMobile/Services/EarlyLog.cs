using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ALHProMobile.Services;

/// <summary>
/// 最早的启动日志：只写文件，不碰 Console。
/// 在 iOS 上 Console.WriteLine 会转到 SystemNative_Log → NSLog，栈已经很深时 os_log 再要一大块栈，直接
/// ___chkstk_darwin 触发 SIGSEGV（真机 01:51 那串 EXC_BAD_ACCESS 就是它）。
/// FirstChance 处理器必须带线程重入保护：处理器内部任何一次 throw 都会再次触发 FirstChance，
/// 不挡住就是无限递归 → 栈溢出。
/// </summary>
public static class EarlyLog
{
	private static readonly object Gate = new object();
	private static int _installed;
	private static int _firstChanceCount;
	private const int MaxFirstChance = 40;

	[ThreadStatic]
	private static bool _inFirstChance;

	public static IEnumerable<string> DirCandidates()
	{
		string docs = null;
		string lib = null;
		string tmp = null;
		string iosDocs = null;
		try { docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
		try { lib = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); } catch { }
		try { tmp = Path.GetTempPath(); } catch { }
#if !ANDROID
		try
		{
			Foundation.NSUrl[] urls = Foundation.NSFileManager.DefaultManager.GetUrls(
				Foundation.NSSearchPathDirectory.DocumentDirectory, Foundation.NSSearchPathDomain.User);
			if (urls != null && urls.Length > 0 && urls[0] != null)
			{
				iosDocs = urls[0].Path;
			}
		}
		catch
		{
		}
#endif
		if (!string.IsNullOrEmpty(iosDocs)) yield return Path.Combine(iosDocs, "logs");
		if (!string.IsNullOrEmpty(docs)) yield return Path.Combine(docs, "logs");
		if (!string.IsNullOrEmpty(lib)) yield return Path.Combine(lib, "logs");
		if (!string.IsNullOrEmpty(tmp)) yield return Path.Combine(tmp, "alh-logs");
	}

	public static void Write(string msg)
	{
#if !ANDROID
		try
		{
			string line = DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\n";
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
		}
		catch
		{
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
			{
				try { Write("!! AppDomain.UnhandledException: " + e.ExceptionObject); } catch { }
			};
		}
		catch { }
		try
		{
			AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
			{
				if (_inFirstChance) return;
				_inFirstChance = true;
				try
				{
					int n = Interlocked.Increment(ref _firstChanceCount);
					if (n > MaxFirstChance) return;
					string head;
					try { head = e.Exception.GetType().FullName + ": " + e.Exception.Message; }
					catch { head = "(exception props failed)"; }
					Write(".. FirstChance #" + n + " " + head);
				}
				catch { }
				finally { _inFirstChance = false; }
			};
		}
		catch { }
		try
		{
			TaskScheduler.UnobservedTaskException += (s, e) =>
			{
				try { Write("!! UnobservedTaskException: " + e.Exception); } catch { }
			};
		}
		catch { }
#endif
	}
}
