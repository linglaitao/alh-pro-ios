using System;
using System.IO;

namespace ALHProMobile.Services;

/// <summary>iOS 启动追踪：写到 Documents/startup.log（开启文件共享后可在「文件」App 里看到）。</summary>
public static class StartupTrace
{
	private static readonly object Gate = new object();

	public static string LogDir
	{
		get
		{
#if IOS
			string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "logs");
#else
			string dir = Path.Combine(Path.GetTempPath(), "alh-logs");
#endif
			Directory.CreateDirectory(dir);
			return dir;
		}
	}

	public static void Write(string msg)
	{
#if IOS
		try
		{
			lock (Gate)
			{
				File.AppendAllText(Path.Combine(LogDir, "startup.log"),
					DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\n");
			}
		}
		catch
		{
		}
#endif
	}
}
