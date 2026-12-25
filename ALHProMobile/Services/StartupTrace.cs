using System;
using System.IO;

namespace ALHProMobile.Services;

/// <summary>启动追踪：全部走 EarlyLog（Documents/logs、Library/logs、tmp 三处都写）。</summary>
public static class StartupTrace
{
	public static string LogDir
	{
		get
		{
			foreach (string d in EarlyLog.DirCandidates())
			{
				try
				{
					Directory.CreateDirectory(d);
					return d;
				}
				catch
				{
				}
			}
			return Path.Combine(Path.GetTempPath(), "alh-logs");
		}
	}

	public static void Write(string msg)
	{
		EarlyLog.Write(msg);
	}
}
